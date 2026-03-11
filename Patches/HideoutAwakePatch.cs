using System.Reflection;
using EFT.Hideout;
using HarmonyLib;
using SPT.Reflection.Patching;
using SPTLeaderboardV2Client.Enums;
using SPTLeaderboardV2Client.Models;
using SPTLeaderboardV2Client.Utils;

namespace SPTLeaderboardV2Client.Patches;
internal class HideoutAwakePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(HideoutScreenOverlay), nameof(HideoutScreenOverlay.Show));
    }

    [PatchPostfix]
    private static void Postfix()
    {
        if (!SettingsModel.Instance.EnableSendData.Value)
            return;
        
        HeartbeatSender.Send(PlayerState.IN_HIDEOUT);
        Utils.Logger.LogDebugWarning("[State] Player entered in hideout");
    }
}