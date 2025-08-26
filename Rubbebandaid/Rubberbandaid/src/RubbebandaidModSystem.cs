using HarmonyLib;
using Rubberbandaid;
using Vintagestory.API.Common;

namespace Rubberbandaid;

public class RubbebandaidModSystem : ModSystem
{
    public const string HarmonyID = "com.chronolegionnaire.rubberbandaid";
    private Harmony harmony;
    public override void StartPre(ICoreAPI api)
    {
        base.StartPre(api);
        ConfigManager.EnsureModConfigLoaded(api);
        if (!Harmony.HasAnyPatches(HarmonyID))
        {
            harmony = new Harmony(HarmonyID);
            harmony.PatchAllUncategorized(); 
        }
    }
}