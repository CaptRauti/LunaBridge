using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Threading;
using LunaBridge.Client.Localization;
using LunaBridge.Client.Theming;
using LunaBridge.Core.Ipc;
using LunaBridge.Core.Video;
using Microsoft.Win32;

namespace LunaBridge.Client;

public partial class MainWindow
{
    private Window? _colorWindow;
    private volatile ColorCorrection? _colorPreview;
    private volatile CameraEntry? _colorCamera;
    private ColorProfile _colorProfile = new();
    private ColorCube? _colorCube;

    private static string ColorFile(CameraEntry cam) => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LunaBridge", $"color-{cam.PipeName}.json");

    private void StudioColorCameraChanged()
    {
        _colorWindow?.Close();
        _colorPreview = null;
        _colorCamera = _cameras[_selected];
        _colorProfile = new();
        _colorCube = null;
        try
        {
            var path = ColorFile(_colorCamera);
            if (!File.Exists(path)) return;
            using var input = File.OpenRead(path);
            if (input.Length > 6L * ColorProfile.MaxCubeLength + 4096) throw new InvalidDataException();
            var profile = JsonSerializer.Deserialize<ColorProfile>(input) ?? throw new InvalidDataException();
            var cube = profile.ParseCube();
            _colorPreview = ColorProfile.Preview(profile.Build(cube), false, false);
            _colorProfile = profile;
            _colorCube = cube;
        }
        catch (Exception ex) { Log($"Studio LUT: {ex.Message}"); }
    }

    private void ApplyStudioColor(byte[] nv12, int w, int h, int stride)
    {
        // The output ring is already graded when the service override is active.
        if (_colorPreview is { } preview && _colorCamera?.Status?.StudioColorActive != true)
            preview.Apply(nv12, w, h, stride);
    }

    private void OpenStudioColor(object sender, RoutedEventArgs e)
    {
        if (_colorWindow != null) { _colorWindow.Activate(); return; }
        var cam = _cameras[_selected];
        if (_colorCamera != cam) StudioColorCameraChanged();
        string T(string de, string en) => Loc.Current == "de" ? de : en;
        var body = new StackPanel { Margin = new Thickness(18) };
        var dialog = _colorWindow = new Window
        {
            Owner = this, ShowInTaskbar = false, Title = cam.Label + T(" · Studiofarben", " · Studio color"),
            Width = 480, MinWidth = 390, Height = Math.Min(805, SystemParameters.WorkArea.Height - 20), MinHeight = 280,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new ScrollViewer { Content = body, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
        };
        dialog.SetResourceReference(BackgroundProperty, "Brush_Window");
        dialog.SetResourceReference(ForegroundProperty, "Brush_Text");
        dialog.SourceInitialized += (_, _) => TitleBar.Apply(dialog, Theme.IsDark);
        var editor = new StackPanel();
        var message = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,0,0,12) };
        body.Children.Add(message);
        AddStudioScopes(body, dialog);
        body.Children.Add(editor);
        var compare = new CheckBox { Content = T("Vergleich: Original anzeigen", "Compare: show original"), Margin = new Thickness(0,10,0,10) };
        var lut = new TextBlock { TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0,4,0,8) };
        bool updating = false, dirty = false, busy = false;
        Action refreshTiles = () => { };
        var output = AddButton(body, "");
        void Preview()
        {
            _colorPreview = ColorProfile.Preview(_colorProfile.Build(_colorCube), compare.IsChecked == true, false);
            lut.Text = "3D LUT: " + (_colorProfile.Name ?? T("Aus", "Off"));
            Refresh();
        }
        Slider AddSlider(string title, int minimum, int value, Action<int> change, int? maximum = null)
        {
            var label = new TextBlock();
            var slider = new Slider { Minimum = minimum, Maximum = maximum ?? minimum + 200, Value = value,
                IsSnapToTickEnabled = true, TickFrequency = 1, Margin = new Thickness(0,4,0,12) };
            AutomationProperties.SetName(slider, title);
            void UpdateLabel() => label.Text = $"{title}   {slider.Value:0} %";
            UpdateLabel();
            slider.ValueChanged += (_, _) =>
            {
                UpdateLabel();
                if (updating) return;
                change((int)slider.Value);
                dirty = true;
                Preview();
            };
            editor.Children.Add(label);
            editor.Children.Add(slider);
            return slider;
        }
        editor.Children.Add(LookTiles((name, text, cube) =>
        {
            _colorProfile = _colorProfile with { Name = name, Cube = text };
            _colorCube = cube;
            dirty = true;
            compare.IsChecked = false;
            Preview();
        }, out refreshTiles));
        var intensity = AddSlider(T("LUT-Stärke", "LUT intensity"), 0, _colorProfile.Intensity,
            v => _colorProfile = _colorProfile with { Intensity = v }, 100);
        var brightness = AddSlider(T("Helligkeit", "Brightness"), -100, _colorProfile.Brightness, v => _colorProfile = _colorProfile with { Brightness = v });
        var contrast = AddSlider(T("Kontrast", "Contrast"), 0, _colorProfile.Contrast, v => _colorProfile = _colorProfile with { Contrast = v });
        var saturation = AddSlider(T("Saettigung", "Saturation"), 0, _colorProfile.Saturation, v => _colorProfile = _colorProfile with { Saturation = v });
        editor.Children.Add(lut);
        var actions = new WrapPanel();
        editor.Children.Add(actions);
        Button AddButton(Panel panel, string text)
        {
            var button = new Button { Content = text, Margin = new Thickness(0,0,6,6) };
            panel.Children.Add(button);
            return button;
        }
        AddButton(actions, T(".cube laden", "Import .cube")).Click += async (_, _) =>
        {
            var file = new OpenFileDialog { Filter = "3D LUT (*.cube)|*.cube" };
            if (file.ShowDialog(dialog) != true) return;
            busy = true;
            Refresh();
            try
            {
                var profile = _colorProfile;
                var name = file.FileName;
                var result = await Task.Run(() =>
                {
                    using var stream = File.OpenRead(name);
                    if (stream.Length > ColorProfile.MaxCubeLength) throw new FormatException("LUT > 16 MiB");
                    using var reader = new StreamReader(stream);
                    var next = profile with { Cube = reader.ReadToEnd(), Name = Path.GetFileName(name) };
                    return (next, cube: next.ParseCube());
                });
                if (_colorWindow != dialog) return;
                (_colorProfile, _colorCube) = result;
                dirty = true;
                Preview();
            }
            catch (Exception ex) { if (_colorWindow == dialog) MessageBox.Show(dialog, ex.Message, T("LUT-Fehler", "LUT error")); }
            finally { busy = false; Refresh(); }
        };
        AddButton(actions, T("LUT entfernen", "Remove LUT")).Click += (_, _) =>
        {
            _colorProfile = _colorProfile with { Cube = null, Name = null };
            _colorCube = null;
            dirty = true;
            Preview();
        };
        void SetLook(ColorProfile profile, ColorCube? cube)
        {
            updating = true;
            brightness.Value = profile.Brightness;
            contrast.Value = profile.Contrast;
            saturation.Value = profile.Saturation;
            intensity.Value = profile.Intensity;
            updating = false;
            _colorProfile = profile;
            _colorCube = cube;
            dirty = true;
            compare.IsChecked = false;
            Preview();
        }
        AddButton(actions, T("Zuruecksetzen", "Reset")).Click += (_, _) => SetLook(new(), null);
        AddStudioTools(actions, dialog, cam, SetLook, value => { busy = value; Refresh(); });
        editor.Children.Add(compare);
        compare.Click += (_, _) => Preview();
        bool CanToggle(bool? active) => _colorWindow == dialog &&
            ColorProfile.CanToggleOutput(active, busy, compare.IsChecked == true, _colorPreview);
        void Refresh()
        {
            if (_colorWindow != dialog) return;
            refreshTiles();
            var state = cam.Status?.StudioColorActive;
            bool active = state == true;
            editor.IsEnabled = !busy && !active;
            output.IsEnabled = CanToggle(state);
            output.Content = active ? T("Ausgabe ausschalten und bearbeiten", "Disable output and edit") : T("Auf virtuelle Kamera und NDI anwenden", "Apply to virtual camera and NDI");
            message.Text = state == null
                ? T("Ausgabe nicht verfügbar. Dienst verbinden oder aktualisieren.", "Output unavailable. Connect or update the service.")
                : !active && _colorPreview == null
                ? T("Look wählen oder Regler ändern und Originalvergleich ausschalten.", "Pick a look or adjust a slider and turn off Compare.")
                : active ? T("Dienst-Ausgabe aktiv bis zum Neustart. Zum Vergleichen erst ausschalten.", "Service output active until restart. Disable to compare.")
                : T("Live-Vorschau · Beim Schliessen fuer diese Kamera gespeichert.", "Live preview · Saved for this camera on close.");
        }
        output.Click += async (_, _) =>
        {
            var state = cam.Status?.StudioColorActive;
            if (!CanToggle(state)) { Refresh(); return; }
            bool enable = state == false;
            busy = true;
            Refresh();
            try
            {
                var reply = await cam.Client.SendAsync(new LunaRequest(ColorOutput.Command, Color: enable ? _colorProfile : null));
                if (reply?.Ok == true)
                {
                    if (cam.Status is { } status) cam.Status = status with { StudioColorActive = enable };
                }
                else if (_colorWindow == dialog) MessageBox.Show(dialog, reply?.Error ?? T("Dienst nicht erreichbar", "Service unavailable"));
            }
            catch (Exception ex) { if (_colorWindow == dialog) MessageBox.Show(dialog, ex.Message); }
            finally { busy = false; Refresh(); }
        };
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
        timer.Tick += (_, _) => Refresh();
        dialog.Closed += (_, _) =>
        {
            timer.Stop();
            refreshTiles = () => { };
            _lookSampleRequested = false;
            _lookSample = null;
            _colorWindow = null;
            compare.IsChecked = false;
            Preview();
            if (!dirty) return;
            var path = ColorFile(cam);
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                using (var stream = File.Create(path + ".tmp")) JsonSerializer.Serialize(stream, _colorProfile);
                File.Move(path + ".tmp", path, true);
            }
            catch (Exception ex) { Log($"Studio LUT: {ex.Message}"); }
        };
        Preview();
        timer.Start();
        dialog.Show();
    }
}
