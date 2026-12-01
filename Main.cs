using BepInEx;

namespace Blasphemous.MapWarp;

[BepInPlugin(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_VERSION)]
[BepInDependency("Blasphemous.ModdingAPI", "3.0.1")]
internal class Main : BaseUnityPlugin
{
    public static MapWarp MapWarp { get; private set; }

    private void Start()
    {
        MapWarp = new MapWarp();
    }
}
