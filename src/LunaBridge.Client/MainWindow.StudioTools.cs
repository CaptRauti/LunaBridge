using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using LunaBridge.Core.Video;
using Microsoft.Win32;

namespace LunaBridge.Client;

public partial class MainWindow
{
    private void AddStudioScopes(Panel body, Window dialog)
    {
        var choice = new ComboBox { ItemsSource = new[] { MonitorText("Scopes: Aus", "Scopes: Off"),
            MonitorText("RGB-Histogramm", "RGB histogram"), "Waveform Y (0–100 IRE)", "Vectorscope Cb / Cr" },
            SelectedIndex = 0, Margin = new Thickness(0,0,0,8) };
        var graph = new Image { Height = 200, Visibility = Visibility.Collapsed };
        var hint = new TextBlock { Text = MonitorText("Warte auf Vorschau ...", "Waiting for preview ..."), Visibility = Visibility.Collapsed };
        body.Children.Add(choice);
        body.Children.Add(hint);
        body.Children.Add(graph);
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        long last = 0;
        void Request()
        {
            var mode = (StudioScope)choice.SelectedIndex;
            if (mode == StudioScope.Off) return;
            if (Environment.TickCount64-last > 1000)
            {
                graph.Source = null;
                hint.Visibility = Visibility.Visible;
            }
            Interlocked.Exchange(ref _scopeRequest, (frame,w,h,stride) =>
            {
                var pixels = StudioScopes.Render(mode, frame,w,h,stride);
                Dispatcher.InvokeAsync(() =>
                {
                    if (_colorWindow != dialog || choice.SelectedIndex != (int)mode) return;
                    last = Environment.TickCount64;
                    hint.Visibility = Visibility.Collapsed;
                    graph.Source = BitmapSource.Create(256,256,96,96,PixelFormats.Bgr32,null,pixels,1024);
                });
            });
        }
        timer.Tick += (_, _) => Request();
        void Stop()
        {
            timer.Stop();
            Interlocked.Exchange(ref _scopeRequest, null);
            graph.Source = null;
            graph.Visibility = hint.Visibility = Visibility.Collapsed;
        }
        choice.SelectionChanged += (_, _) =>
        {
            Stop();
            if (choice.SelectedIndex <= 0) return;
            graph.Stretch = choice.SelectedIndex == (int)StudioScope.Vectorscope ? Stretch.Uniform : Stretch.Fill;
            graph.Visibility = Visibility.Visible;
            Request();
            timer.Start();
        };
        dialog.Closed += (_, _) => Stop();
    }

    private void AddStudioTools(Panel actions, Window dialog, CameraEntry cam,
        Action<ColorProfile, ColorCube?> set, Action<bool> busy)
    {
        void Tool(string label, Func<Task> run)
        {
            var button = new Button { Content = label, Margin = new Thickness(0,0,6,6) };
            actions.Children.Add(button);
            button.Click += async (_, _) =>
            {
                busy(true);
                try { await run(); }
                catch (Exception ex) { if (_colorWindow == dialog) MessageBox.Show(dialog, ex.Message, label); }
                finally { busy(false); }
            };
        }
        const string filter = "LunaBridge Look (*.lunalook)|*.lunalook";
        Tool(MonitorText("Look speichern", "Save look"), async () =>
        {
            var file = new SaveFileDialog { Filter = filter, DefaultExt = ".lunalook" };
            if (file.ShowDialog(dialog) != true || _colorWindow != dialog) return;
            await using var stream = File.Create(file.FileName);
            await JsonSerializer.SerializeAsync(stream, new StudioLookFile(1, _colorProfile));
        });
        Tool(MonitorText("Look importieren", "Import look"), async () =>
        {
            var file = new OpenFileDialog { Filter = filter };
            if (file.ShowDialog(dialog) != true) return;
            var path = file.FileName;
            var look = await Task.Run(() => { using var stream = File.OpenRead(path); return StudioLookFile.Read(stream); });
            if (_colorWindow == dialog) set(look.Profile, look.Cube);
        });
        Tool(MonitorText("Weissabgleich: Pipette", "White balance: dropper"), () =>
        {
            var (data,w,h,stride) = StudioFrame(cam);
            var bgra = new byte[w*h*4];
            Nv12.ToBgra32(data,w,h,stride,bgra);
            var image = new Image { Cursor = Cursors.Cross, Stretch = Stretch.Uniform,
                Source = BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,bgra,w*4) };
            var picker = new Window { Owner = dialog, Content = image, Background = Brushes.Black,
                Title = MonitorText("Neutrale Flaeche anklicken · Esc: Abbruch", "Click a neutral patch · Esc: cancel"),
                Width = 800, Height = 490, WindowStartupLocation = WindowStartupLocation.CenterOwner };
            picker.KeyDown += (_, e) => { if (e.Key == Key.Escape) picker.Close(); };
            image.MouseLeftButtonDown += (_, e) =>
            {
                var p = e.GetPosition(image);
                int x = (int)(w*p.X/image.ActualWidth), y = (int)(h*p.Y/image.ActualHeight);
                if ((uint)x >= w || (uint)y >= h) return;
                var sample = StudioSample.Measure(data,w,h,stride,(x,y));
                set(sample.Balance(_colorProfile), _colorCube);
                picker.Close();
            };
            picker.ShowDialog();
            return Task.CompletedTask;
        });
        foreach (var other in _cameras.Where(c => c != cam))
            Tool(MonitorText("Farbabgleich mit ", "Match color to ") + other.Label, () =>
            {
                if (MessageBox.Show(dialog, MonitorText("Gleiches Motiv auf beiden Kameras einstellen. Look durch Abgleich der Bildmittelwerte ersetzen?",
                    "Frame the same scene on both cameras. Replace look with a frame-average match?"), other.Label, MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                {
                    var a = StudioFrame(cam);
                    var b = StudioFrame(other);
                    set(StudioSample.Measure(a.Data,a.W,a.H,a.Stride).Match(StudioSample.Measure(b.Data,b.W,b.H,b.Stride)), null);
                }
                return Task.CompletedTask;
            });
    }

    private static (byte[] Data, int W, int H, int Stride) StudioFrame(CameraEntry camera)
    {
        if (camera.Status?.RingName is { Length: > 0 } name)
        {
            using var ring = FrameRing.Open(name);
            var data = new byte[ring.FrameBytes];
            if (ring.TryReadLatest(data, out _, out _)) return (data,ring.Width,ring.Height,ring.Stride);
        }
        throw new InvalidOperationException(camera.Label + MonitorText(": Kein Bild", ": No frame"));
    }
}
