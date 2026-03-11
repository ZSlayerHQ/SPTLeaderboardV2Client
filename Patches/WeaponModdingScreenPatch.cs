using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI.WeaponModding;
using SPT.Reflection.Patching;
using SPTLeaderboardV2Client.Enums;
using SPTLeaderboardV2Client.Models;
using SPTLeaderboardV2Client.Utils;

namespace SPTLeaderboardV2Client.Patches;
internal class WeaponModdingScreenPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(WeaponModdingScreen).GetMethod(
            "Show",
            BindingFlags.Instance | BindingFlags.Public,
            null,
            new[]
            {
                typeof(Item),
                typeof(InventoryController),
                typeof(CompoundItem[])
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
            HeartbeatSender.Send(PlayerState.IN_MODDING);
            Utils.Logger.LogDebugWarning("[State] Player opened WeaponModding screen");
        }

        return true;
    }
}