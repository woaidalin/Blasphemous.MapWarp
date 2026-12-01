using Blasphemous.ModdingAPI;

namespace Blasphemous.MapWarp;

/// <summary>
/// Registers the mod. All behavior lives in its Harmony patch classes, which
/// ModdingAPI applies when this instance is created.
/// </summary>
public class MapWarp : BlasMod
{
    internal MapWarp() : base(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_AUTHOR, ModInfo.MOD_VERSION) { }
}
