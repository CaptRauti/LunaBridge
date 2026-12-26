using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using LunaBridge.Core.Video;

namespace LunaBridge.Client;

public partial class MainWindow
{
    private volatile bool _lookSampleRequested;
    private LookThumbnail? _lookSample;

    private UniformGrid LookTiles(Action<string, string, ColorCube> pick, out Action refresh)
    {
        const int w = LookThumbnail.Width, h = LookThumbnail.Height;
        var grid = new UniformGrid { Columns = 3, Margin = new Thickness(0,0,0,10) };
        var tiles = new List<(Image Image, ColorCube Cube)>();
        foreach (var look in StudioLook.All)
        {
            string text = look.CreateCube();
            var cube = ColorCube.Read(new StringReader(text));
            var tile = new StackPanel();
            var image = new Image { Height = h };
            tiles.Add((image, cube));
            tile.Children.Add(image);
            tile.Children.Add(new TextBlock { Text = look.Name, HorizontalAlignment = HorizontalAlignment.Center, FontSize = 12 });
            var button = new Button { Content = tile, Margin = new Thickness(2), Padding = new Thickness(2), Height = 90 };
            System.Windows.Automation.AutomationProperties.SetName(button, look.Name);
            button.Click += (_, _) => pick(look.Name, text, cube);
            grid.Children.Add(button);
        }
        var chart = LookThumbnail.Capture([], 0, 0, 0, true);
        LookThumbnail? last = null;
        ColorProfile? previous = null;
        refresh = () =>
        {
            bool active = _colorCamera?.Status?.StudioColorActive == true;
            if (active) _lookSample = null;
            _lookSampleRequested = !active && _lookSample == null;
            var source = _lookSample ?? chart;
            if (last == source && previous == _colorProfile) return;
            last = source;
            previous = _colorProfile;
            foreach (var (image, cube) in tiles)
                image.Source = BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,source.Render(_colorProfile, cube),w*4);
        };
        return grid;
    }
}
