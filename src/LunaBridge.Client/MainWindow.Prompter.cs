using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace LunaBridge.Client;

public partial class MainWindow
{
    private Window? _prompter;
    private string _prompterText = string.Empty;

    private void OpenPrompter(object sender, RoutedEventArgs e)
    {
        if (_prompter != null)
        {
            if (_prompter.WindowState == WindowState.Minimized) _prompter.WindowState = WindowState.Normal;
            _prompter.Activate();
            return;
        }

        // Im Bedienbereich neben der Vorschau starten, auch bei maximiertem Hauptfenster.
        var origin = PresentationSource.FromVisual(this)!.CompositionTarget.TransformFromDevice
            .Transform(PointToScreen(new Point()));
        double previewRight = PreviewCard.TranslatePoint(new Point(PreviewCard.ActualWidth, 0), this).X;
        double left = Math.Clamp(previewRight + 12, 12, Math.Max(12, ActualWidth - 360));
        var window = new Window
        {
            Owner = this, Title = "LunaBridge - Teleprompter", ResizeMode = ResizeMode.CanResize,
            MinWidth = 340, MinHeight = 260, Width = Math.Min(720, ActualWidth - left - 12),
            Height = Math.Min(480, ActualHeight - 60), Left = origin.X + left, Top = origin.Y + 40
        };
        window.SetResourceReference(BackgroundProperty, "Brush_Window");
        window.SourceInitialized += (_, _) => Theming.TitleBar.Apply(window, Theming.Theme.IsDark);

        var root = new DockPanel();
        var bar = new WrapPanel { Margin = new Thickness(6) };
        DockPanel.SetDock(bar, Dock.Top);
        root.Children.Add(bar);
        var import = new Button { Content = "TXT / MD..." };
        var play = new Button { Content = "▶ Start", MinWidth = 85 };
        var reset = new Button();
        reset.SetResourceReference(ContentProperty, "Set_Reset");
        var mirror = new CheckBox();
        mirror.SetResourceReference(ContentProperty, "Chk_Mirror");
        var label = new TextBlock();
        label.SetResourceReference(TextBlock.TextProperty, "Lb_PatrolSpeed");
        var speed = new Slider { Width = 125, Minimum = 5, Maximum = 180, Value = 40, IsSnapToTickEnabled = true };
        System.Windows.Automation.AutomationProperties.SetLabeledBy(speed, label);
        var rate = new TextBlock { Text = "40 px/s", MinWidth = 60 };
        speed.ValueChanged += (_, _) => rate.Text = $"{speed.Value:0} px/s";
        foreach (var item in new FrameworkElement[] { import, play, reset, mirror, label, speed, rate })
        {
            item.VerticalAlignment = VerticalAlignment.Center;
            item.Margin = new Thickness(4);
            bar.Children.Add(item);
        }

        var script = new TextBox
        {
            Text = _prompterText, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap,
            FontSize = 36, Background = Brushes.Black, Foreground = Brushes.White, CaretBrush = Brushes.White,
            Padding = new Thickness(18), VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            RenderTransformOrigin = new Point(0.5, 0.5)
        };
        root.Children.Add(script);
        window.Content = root;
        mirror.Click += (_, _) => script.RenderTransform = mirror.IsChecked == true
            ? new ScaleTransform(-1, 1) : Transform.Identity;

        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        var clock = new Stopwatch();
        double offset = 0;
        void Pause()
        {
            timer.Stop();
            clock.Stop();
            script.IsReadOnly = false;
            play.Content = "▶ Start";
        }
        timer.Tick += (_, _) =>
        {
            offset += speed.Value * clock.Elapsed.TotalSeconds;
            clock.Restart();
            script.ScrollToVerticalOffset(offset);
            if (offset >= script.ExtentHeight - script.ViewportHeight) Pause();
        };
        play.Click += (_, _) =>
        {
            if (timer.IsEnabled) { Pause(); return; }
            offset = script.VerticalOffset;
            if (offset >= script.ExtentHeight - script.ViewportHeight) offset = 0;
            script.IsReadOnly = true;
            play.Content = "Ⅱ Pause";
            clock.Restart();
            timer.Start();
        };
        script.PreviewMouseWheel += (_, _) => Pause();
        script.PreviewMouseDown += (_, _) => Pause();
        reset.Click += (_, _) => { Pause(); script.ScrollToHome(); };
        import.Click += async (_, _) =>
        {
            Pause();
            var file = new OpenFileDialog { Filter = "TXT / MD|*.txt;*.md" };
            if (file.ShowDialog(window) != true) return;
            import.IsEnabled = play.IsEnabled = script.IsEnabled = false;
            try
            {
                if (new FileInfo(file.FileName).Length > 1024 * 1024) throw new IOException("Max. 1 MiB");
                script.Text = await File.ReadAllTextAsync(file.FileName);
                script.ScrollToHome();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                if (window.IsVisible) MessageBox.Show(window, ex.Message, window.Title, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally { import.IsEnabled = play.IsEnabled = script.IsEnabled = true; }
        };
        window.Closed += (_, _) => { Pause(); _prompterText = script.Text; _prompter = null; };
        _prompter = window;
        window.Show();
        script.Focus();
    }
}