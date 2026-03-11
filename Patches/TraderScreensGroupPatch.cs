using System.Reflection;
using EFT.UI;
using SPT.Reflection.Patching;
using SPTLeaderboardV2Client.Enums;
using SPTLeaderboardV2Client.Models;
using SPTLeaderboardV2Client.Utils;

namespace SPTLeaderboardV2Client.Patches;
internal class TraderScreensGroupPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(TraderScreensGroup).GetMethod(
            "Show",
            BindingFlags.Instance | BindingFlags.Public,
            null,
            new[]
            {
                typeof(TraderScreensGroup.GClass3888)
            },
            null
        );
    }

    [PatchPrefix]
    static bool Prefix()
    {
        if (!SettingsModel.Instance.EnableSendData.Value)
            return true;

        if (!PlayerHelper.HasRaidStarted())
        {
            HeartbeatSender.Send(PlayerState.IN_TRADING); 
            Utils.Logger.LogDebugWarning("[State] Player opened Trader screen");
        }

        return true;
    }
}