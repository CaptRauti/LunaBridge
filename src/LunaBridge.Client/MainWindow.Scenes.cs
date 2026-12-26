using System.IO;
using LunaBridge.Client.Localization;
using LunaBridge.Core.Config;
using LunaBridge.Core.Http;
using LunaBridge.Core.Presets;
using LunaBridge.Core.Protocol;

namespace LunaBridge.Client;

public partial class MainWindow
{
    private readonly SceneStore _scenes = new(Path.Combine(Path.GetDirectoryName(SettingsStore.DefaultPath)!, "Scenes"));
    private bool _sceneBusy;

    private async void SceneCommand(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_sceneBusy || SceneSlot.SelectedItem is not int slot) return;
        var camera = _selected;
        var save = sender == SceneSave;
        var title = $"{_cameras[camera].Label} · {Loc.T("Studio_Scene")} {slot}";
        SceneStrip.IsEnabled = false;
        SceneFeedback.Text = string.Empty;
        try
        {
            if (save && _scenes.Load(_cameras[camera].PipeName, slot) != null &&
                System.Windows.MessageBox.Show(this, Loc.T("Studio_Replace"), title,
                    System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question,
                    System.Windows.MessageBoxResult.No) != System.Windows.MessageBoxResult.Yes) return;
            if (camera != _selected) return;
            var action = save ? LocalControlAction.SaveScene : LocalControlAction.RecallScene;
            var result = await ExecuteSceneAsync(new LocalControlRequest(action, slot));
            if (camera != _selected) return;
            SceneFeedback.Text = result.StatusCode == 200 ? "✓" : "⚠";
            if (result.StatusCode != 200) Log(Loc.F("Rep_EndpointFailed", title));
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            Log($"{title}: {ex.Message}");
            if (camera == _selected) SceneFeedback.Text = "⚠";
        }
        finally { SceneStrip.IsEnabled = true; }
    }

    private async Task<LocalControlReply> ExecuteSceneAsync(LocalControlRequest request)
    {
        var cam = _cameras[_selected];
        var client = cam.Client;
        int slot = request.Slot;
        var transform = _runningTransform;
        bool SameCamera() => ReferenceEquals(client, Client) && transform == _runningTransform;
        LocalControlReply Failed(string step) => LocalControlReply.Error(409, Loc.F("Rep_EndpointFailed", step));
        if (_sceneBusy || _zoomBusy || _imageBusy || _imageEvDragging || !client.IsConnected)
            return Failed(request.Action.ToString());

        _sceneBusy = true;
        try
        {
            if (request.Action == LocalControlAction.SaveScene)
            {
                var lens = CurrentLensId;
                var zoom = ZoomSlider.Value;
                var angle = await RunForResultAsync(Loc.F("Act_PresetSave", slot), () => client.GetAngleAsync());
                if (!SameCamera() || angle is not { Ok: true, Yaw: { } yaw, Pitch: { } pitch })
                    return Failed("PTZ");
                var page = await RunForResultAsync(Loc.T("Act_GetImage"), () => client.GetImageAsync());
                if (!SameCamera() || page is not { Ok: true, Image: { } image } ||
                    lens != CurrentLensId || zoom != ZoomSlider.Value) return Failed("Image");
                // Axis sign changes are their own inverse: store operator coordinates, not wire values.
                var axes = transform.ApplyOperatorAxes(yaw, pitch);
                _scenes.Save(cam.PipeName, slot, new(axes.Yaw, axes.Pitch, zoom, lens, image));
            }
            else
            {
                var scene = _scenes.Load(cam.PipeName, slot);
                if (scene is null) return Failed($"Scene {slot}");
                PausePatrolForManualInput();
                var zoom = await RunForResultAsync(Loc.F("Act_SetZoom", scene.Zoom),
                    () => client.SetZoomAsync(scene.Zoom, false, scene.Lens));
                if (!SameCamera() || zoom is not { Ok: true }) return Failed("Zoom");
                if (CurrentLensId != scene.Lens)
                {
                    // The lens was already sent. Do not send the slider minimum via Checked.
                    var lens = scene.Lens == LunaPhotography.TeleZoom.Id ? LensTele : LensWide;
                    lens.Checked -= ZoomLens_Changed;
                    try { lens.IsChecked = true; ApplyLensWindow(); }
                    finally { lens.Checked += ZoomLens_Changed; }
                }
                ZoomSlider.Value = _sentZoom = scene.Zoom;
                var (yaw, pitch) = transform.ApplyOperatorAxes(scene.Yaw, scene.Pitch);
                var angle = await RunForResultAsync(Loc.F("Act_PresetRecall", slot), () => client.SetAngleAsync(0, pitch, yaw));
                if (!SameCamera() || angle is not { Ok: true }) return Failed("PTZ");
                YawSlider.Value = _sentYaw = scene.Yaw;
                PitchSlider.Value = _sentPitch = scene.Pitch;
                RefreshPresetBar();
                var page = await RunForResultAsync(ImageSummary(scene.Image), () => client.SetImageAsync(scene.Image));
                if (!SameCamera() || page is not { Ok: true, Image: { } image }) return Failed("Image");
                _sentImage = image;
                ApplyImage(image);
            }
            return LocalControlReply.Ok(new LocalControlDone(Slot: slot));
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            Log($"Scene {slot}: {ex.Message}");
            return Failed($"Scene {slot}");
        }
        finally { _sceneBusy = false; }
    }
}
