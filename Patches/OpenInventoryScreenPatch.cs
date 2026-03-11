using System.Reflection;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.UI;
using SPT.Reflection.Patching;
using SPTLeaderboardV2Client.Enums;
using SPTLeaderboardV2Client.Models;
using SPTLeaderboardV2Client.Utils;

namespace SPTLeaderboardV2Client.Patches;
internal class OpenInventoryScreenPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(InventoryScreen).GetMethod(
            "Show",
            BindingFlags.Instance | BindingFlags.Public,
            null,
            [
                typeof(IHealthController),
                typeof(InventoryController),
                typeof(AbstractQuestControllerClass),
                typeof(AbstractAchievementControllerClass),
                typeof(AbstractPrestigeControllerClass),
                typeof(CompoundItem),
                typeof(EInventoryTab),
                typeof(ISession),
                typeof(ItemContextAbstractClass),
                typeof(bool)
            ],
            null
        );

    [PatchPrefix]
    static bool Prefix()
    {
        if (!SettingsModel.Instance.EnableSendData.Value)
            return true;
        
        if (!PlayerHelper.HasRaidStarted())
        {
            HeartbeatSender.Send(PlayerState.IN_STASH);
            Utils.Logger.LogDebugWarning("[State] Player opened Inventory screen");
        }

        return true;
    }
}