using System.Reflection;
using EFT;
using SPT.Reflection.Patching;
using SPTLeaderboardV2Client.Utils;

namespace SPTLeaderboardV2Client.Patches;
public class OnGameWorldDisposePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(GameWorld).GetMethod(
            "Dispose",
            BindingFlags.Instance | BindingFlags.Public);

    [PatchPrefix]
    static void Prefix()
    {
#if DEBUG
        OverlayDebug.Instance.Disable();
#endif
        Utils.Logger.LogDebugWarning("Player dispose world");
    }
}