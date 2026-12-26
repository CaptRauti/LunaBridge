using System.Windows;
using System.IO;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using LunaBridge.Core.Video;

namespace LunaBridge.Client;

public partial class MainWindow
{
    private volatile StudioMonitorSettings _monitor = new();
    private volatile float _focusX = .5f, _focusY = .5f;
    private string MonitorPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "LunaBridge", $"monitor-{_cameras[_selected].ServiceName}.json");

    private void SetupStudioMonitor()
    {
        MonitorCameraChanged();
        WirePreview(PreviewImage, null);
    }

    private void MonitorCameraChanged()
    {
        _focusX = _focusY = .5f;
        _monitor = StudioMonitorSettings.Load(MonitorPath);
        var tools = _monitor.Tools;
        MonitorHistogram.IsChecked = tools.HasFlag(MonitorTools.Histogram);
        MonitorZebra.IsChecked = tools.HasFlag(MonitorTools.Zebra);
        MonitorPeaking.IsChecked = tools.HasFlag(MonitorTools.Peaking);
        MonitorThirds.IsChecked = tools.HasFlag(MonitorTools.Thirds);
        MonitorPortrait.IsChecked = tools.HasFlag(MonitorTools.Portrait);
    }

    private void DrawStudioMonitor(byte[] nv12, int w, int h, int stride, byte[] bgra)
    {
        Interlocked.Exchange(ref _scopeRequest, null)?.Invoke(nv12, w, h, stride);
        PreviewMonitor.Draw(nv12, w, h, stride, bgra, _monitor, _focusX, _focusY);
    }

    private Action<byte[], int, int, int>? _scopeRequest;

    private void WirePreview(Image image, Window? full)
    {
        image.PreviewMouseWheel += (_, e) =>
        {
            if (Keyboard.Modifiers == ModifierKeys.Control && e.Delta != 0 && image.Source != null &&
                ZoomSlider.IsEnabled && Client.IsConnected) ZoomSlider_MouseWheel(ZoomSlider, e);
        };
        image.MouseMove += (_, e) =>
        {
            if (_monitor.Loupe == 0 || image.ActualWidth <= 0 || image.ActualHeight <= 0) return;
            var p = e.GetPosition(image);
            _focusX = (float)(p.X / image.ActualWidth);
            _focusY = (float)(p.Y / image.ActualHeight);
        };
        image.MouseLeftButtonDown += (_, e) =>
        {
            if (e.ClickCount != 2) return;
            e.Handled = true;
            if (full != null) { full.Close(); return; }
            if (image.Source == null) return;
            var mirror = new Image { Stretch = Stretch.Uniform };
            mirror.SetBinding(Image.SourceProperty, new Binding(nameof(Image.Source)) { Source = image });
            var window = new Window
            {
                Owner = this, Content = mirror, Background = Brushes.Black, ShowInTaskbar = false,
                WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            WirePreview(mirror, window);
            window.KeyDown += (_, key) => { if (key.Key == Key.Escape) window.Close(); };
            window.Loaded += (_, _) => window.WindowState = WindowState.Maximized;
            window.ShowDialog();
        };
    }

    private void MonitorChanged(object sender, RoutedEventArgs e)
    {
        var tools = MonitorTools.None;
        if (MonitorHistogram.IsChecked == true) tools |= MonitorTools.Histogram;
        if (MonitorZebra.IsChecked == true) tools |= MonitorTools.Zebra;
        if (MonitorPeaking.IsChecked == true) tools |= MonitorTools.Peaking;
        if (MonitorThirds.IsChecked == true) tools |= MonitorTools.Thirds;
        if (MonitorPortrait.IsChecked == true) tools |= MonitorTools.Portrait;
        _monitor = _monitor with { Tools = tools };
        try { _monitor.Save(MonitorPath); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { Log(MonitorText("Vorschau nicht gespeichert: ", "Preview settings not saved: ") + ex.Message); }
    }
}
