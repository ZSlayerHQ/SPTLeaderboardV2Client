using System.Reflection;
using EFT;
using SPT.Reflection.Patching;
using SPTLeaderboardV2Client.Utils;

namespace SPTLeaderboardV2Client.Patches;
public class OnGameWorldStartPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(GameWorld).GetMethod(
            "OnGameStarted",
            BindingFlags.Instance | BindingFlags.Public);

    [PatchPostfix]
    static void PostFix()
    {
#if DEBUG
        OverlayDebug.Instance.Enable();
#endif
        Utils.Logger.LogDebugWarning("Player started world");
    }
}