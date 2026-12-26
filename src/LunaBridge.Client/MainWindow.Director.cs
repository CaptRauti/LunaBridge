using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using LunaBridge.Client.Theming;
using LunaBridge.Core.Video;

namespace LunaBridge.Client;

public partial class MainWindow
{
    private Window? _directorWindow;

    private void Director_Click(object sender, RoutedEventArgs e)
    {
        if (_directorWindow is { } existing)
        {
            if (existing.WindowState == WindowState.Minimized) existing.WindowState = WindowState.Normal;
            existing.Activate(); return;
        }
        var host = new DirectorHost();
        var stop = new CancellationTokenSource();
        var root = new DockPanel { Margin = new Thickness(14) };
        var window = _directorWindow = new Window
        {
            Title = "LunaBridge Director", Owner = this, Content = root,
            Width = 1040, Height = 590, MinWidth = 720, MinHeight = 480,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        window.SetResourceReference(BackgroundProperty, "Brush_Window");
        window.SourceInitialized += (_, _) => TitleBar.Apply(window, Theme.IsDark);
        var status = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(6) };
        DockPanel.SetDock(status, Dock.Bottom); root.Children.Add(status);
        var controls = new StackPanel();
        DockPanel.SetDock(controls, Dock.Bottom); root.Children.Add(controls);
        var choices = new WrapPanel(); var output = new WrapPanel();
        controls.Children.Add(choices); controls.Children.Add(output);
        var buttons = new Dictionary<string, (Button Button, string Label)>();
        var hint = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(6) };
        controls.Children.Add(hint);
        void Add(Panel row, string label, string command)
        {
            var button = new Button { Content = label, Margin = new Thickness(3), MinWidth = 48 };
            buttons.Add(command, (button, label));
            button.Click += (_, _) => host.Execute(command);
            row.Children.Add(button);
        }
        Add(choices, "A", "preview A"); Add(choices, "B", "preview B"); Add(choices, "Split", "preview Split");
        Add(choices, "PiP: B in A", "preview Pip"); Add(choices, "PiP: A in B", "preview ReversePip");
        choices.Children.Add(new TextBlock { Text = "   PiP", VerticalAlignment = VerticalAlignment.Center });
        Add(choices, "↖", "position 24 24"); Add(choices, "↗", "position 936 24");
        Add(choices, "↙", "position 24 516"); Add(choices, "↘", "position 936 516");
        Add(output, "CUT [C]", "cut"); Add(output, "Fade 0.5 s [F]", "fade"); Add(output, "Fade 1 s [G]", "fade 1000");
        Add(output, "Auto ON", "auto on"); Add(output, "Auto OFF", "auto off");
        Add(output, "NDI LAN ON", "ndi on"); Add(output, "NDI OFF", "ndi off");
        var screens = new UniformGrid { Rows = 1, Columns = 2 };
        root.Children.Add(screens);
        var headers = new Dictionary<string, TextBlock>();
        var stage = new Canvas { Width = 1280, Height = 720 };
        var inset = new Border { Width = 320, Height = 180, BorderThickness = new Thickness(5),
            BorderBrush = Brushes.SpringGreen, Background = Brushes.Transparent, Cursor = Cursors.SizeAll,
            Visibility = Visibility.Collapsed, ToolTip = "Drag to position PiP in preview" };
        Point grab = default;
        inset.MouseLeftButtonDown += (_, e) =>
        {
            if (host.State.Fade) return;
            grab = e.GetPosition(inset);
            e.Handled = inset.CaptureMouse();
        };
        inset.MouseMove += (_, e) =>
        {
            if (!inset.IsMouseCaptured) return;
            if (e.LeftButton != MouseButtonState.Pressed || host.State.Fade) { inset.ReleaseMouseCapture(); return; }
            var delta = e.GetPosition(stage) - grab;
            int x = (int)Math.Clamp(delta.X, 0, 960) & ~1;
            int y = (int)Math.Clamp(delta.Y, 0, 540) & ~1;
            host.Execute($"position {x} {y}");
        };
        inset.MouseLeftButtonUp += (_, _) => inset.ReleaseMouseCapture();
        window.PreviewKeyDown += (_, e) =>
        {
            if (Keyboard.Modifiers != ModifierKeys.None || !controls.IsEnabled || inset.IsMouseCaptured) return;
            var command = e.Key switch { Key.C => "cut", Key.F => "fade", Key.G => "fade 1000", _ => null };
            if (command == null) return;
            e.Handled = true;
            if (!e.IsRepeat && buttons[command].Button.IsEnabled) host.Execute(command);
        };
        WriteableBitmap Screen(string title, Brush border)
        {
            var bmp = new WriteableBitmap(1280, 720, 96, 96, PixelFormats.Bgra32, null);
            var panel = new DockPanel { Margin = new Thickness(4) };
            var header = new TextBlock { Text = title, FontWeight = FontWeights.Bold, Margin = new Thickness(0,0,0,6) };
            headers.Add(title, header);
            DockPanel.SetDock(header, Dock.Top); panel.Children.Add(header);
            var image = new Image { Source = bmp, Stretch = Stretch.Uniform };
            var frame = new Border { BorderBrush = border, BorderThickness = new Thickness(2), Background = Brushes.Black };
            if (title == "PREVIEW")
            {
                image.Width = 1280; image.Height = 720;
                stage.Children.Add(image); stage.Children.Add(inset);
                frame.Child = new Viewbox { Child = stage, Stretch = Stretch.Uniform };
            }
            else frame.Child = image;
            panel.Children.Add(frame);
            screens.Children.Add(panel); return bmp;
        }
        var preview = Screen("PREVIEW", Brushes.SeaGreen); var program = Screen("PROGRAM", Brushes.IndianRed);
        var next = new byte[Mixer720.Pixels * 4]; var live = new byte[next.Length];
        string? last = null;
        void Refresh(string text)
        {
            if (last == text) return;
            last = text;
            var s = host.State;
            var p = s.Preview;
            bool pip = p.Layout is MixerLayout.Pip or MixerLayout.ReversePip;
            inset.Visibility = pip ? Visibility.Visible : Visibility.Collapsed;
            inset.IsHitTestVisible = !s.Fade;
            Canvas.SetLeft(inset, p.X); Canvas.SetTop(inset, p.Y);
            headers["PREVIEW"].Text = $"PREVIEW   ·   {p.Layout}" + (pip ? $"   ({p.X}, {p.Y})" : "");
            headers["PROGRAM"].Text = $"PROGRAM   ·   {s.Actual}" + (s.Actual != s.Program.Layout ? $"   (Auto · {s.Program.Layout} standby)" : "") + (s.Fade ? "   ·   FADE…" : "");
            foreach (var (cmd, info) in buttons)
            {
                bool active = cmd == $"preview {p.Layout}" || (pip && cmd == $"position {p.X} {p.Y}") ||
                    cmd == (s.Auto ? "auto on" : "auto off") || cmd == (s.Ndi ? "ndi on" : "ndi off");
                info.Button.Content = (active ? "✓ " : "") + info.Label;
                info.Button.FontWeight = active ? FontWeights.Bold : FontWeights.Normal;
                info.Button.IsEnabled = (!cmd.StartsWith("position") || pip) &&
                    (!s.Fade || cmd == "cut" || cmd.StartsWith("auto") || cmd.StartsWith("ndi"));
            }
            hint.Text = !s.A && !s.B ? "No camera signal" : s.Auto && s.A != s.B
                ? $"Auto protects PROGRAM: only {(s.A ? "A" : "B")} is live. Auto OFF allows Split, PiP and black areas on air."
                : "Choose a preview, then CUT or Fade to send it to PROGRAM. Arrows move the PiP inset.";
            if (pip) hint.Text += "  Drag the green frame in PREVIEW.";
            int ndiIndex = text.IndexOf("NDI=", StringComparison.Ordinal);
            status.Text = $"A: {(s.A ? "LIVE" : "offline")}     B: {(s.B ? "LIVE" : "offline")}     " + text[Math.Max(0, ndiIndex)..];
        }
        int pending = 0;
        host.Frame += (a, b, text) =>
        {
            if (Interlocked.Exchange(ref pending, 1) != 0) return;
            Nv12.ToBgra32(a, 1280, 720, 1280, next);
            Nv12.ToBgra32(b, 1280, 720, 1280, live);
            Dispatcher.InvokeAsync(() =>
            {
                var rect = new Int32Rect(0, 0, 1280, 720);
                preview.WritePixels(rect, next, 5120, 0); program.WritePixels(rect, live, 5120, 0);
                Refresh(text); Interlocked.Exchange(ref pending, 0);
            });
        };
        window.Closed += (_, _) => { stop.Cancel(); _directorWindow = null; };
        window.Loaded += async (_, _) =>
        {
            try { await Task.Run(() => host.Run(stop.Token)); }
            catch (Exception ex) { status.Text = ex.Message; controls.IsEnabled = false; }
        };
        window.Show();
    }
}
