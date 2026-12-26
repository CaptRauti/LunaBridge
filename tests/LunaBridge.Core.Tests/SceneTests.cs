using LunaBridge.Core.Http;
using LunaBridge.Core.Presets;
using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

public class SceneTests
{
    [Theory]
    [InlineData("POST", "1/save", LocalControlAction.SaveScene, 1)]
    [InlineData("POST", "6/recall/?x", LocalControlAction.RecallScene, 6)]
    [InlineData("GET", "1/save", LocalControlAction.MethodNotAllowed, 0)]
    [InlineData("POST", "7/save", LocalControlAction.BadSlot, 0)]
    [InlineData("POST", "01/recall", LocalControlAction.BadSlot, 0)]
    [InlineData("POST", "2/delete", LocalControlAction.NotFound, 0)]
    public void Routes(string verb, string suffix, LocalControlAction expected, int slot)
        => Assert.Equal(new LocalControlRequest(expected, slot), LocalControlRoutes.Parse(verb, "/api/scene/" + suffix));

    [Fact]
    public void SceneSurvivesRestartAndRejectsBadOverwrite()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var store = new SceneStore(dir.FullName);
            var lens = LunaPhotography.WideZoom;
            var scene = new CameraScene(-40, 15, lens.Min, lens.Id, new ImageSettings(Kelvin: 5600, EvTenths: 10));
            store.Save("one", 3, scene);
            store = new SceneStore(dir.FullName);
            Assert.Equal(scene, store.Load("ONE", 3));
            Assert.Null(store.Load("two", 3));
            Assert.Null(store.Load("one", 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => store.Load("one", 7));
            Assert.Throws<InvalidDataException>(() => store.Save("one", 3, scene with { Zoom = double.NaN }));
            Assert.Equal(scene, store.Load("one", 3));
            var next = scene with { Image = ImageSettings.Auto };
            store.Save("one", 3, next);
            Assert.Equal(next, store.Load("one", 3));
            File.WriteAllText(Assert.Single(dir.GetFiles()).FullName, "{}");
            Assert.Throws<System.Text.Json.JsonException>(() => store.Load("one", 3));
        }
        finally { dir.Delete(true); }
    }
}
