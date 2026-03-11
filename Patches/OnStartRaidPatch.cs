using System;
using System.Reflection;
using EFT;
using SPT.Reflection.Patching;
using SPTLeaderboardV2Client.Integrations;
using SPTLeaderboardV2Client.Models;
using SPTLeaderboardV2Client.Utils;
using UnityEngine;

namespace SPTLeaderboardV2Client.Patches;
internal class OnStartRaidPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(Class308).GetMethod(
            "LocalRaidStarted",
            BindingFlags.Instance | BindingFlags.Public);

    [PatchPrefix]
    static bool Prefix(LocalRaidSettings settings)
    {
        if (!SettingsModel.Instance.EnableSendData.Value)
            return true;
        
        HitsTracker.Instance.Clear();
        PauseModInterop.OnRaidStart();

        LeaderboardPlugin.Instance.TrackingLoot.OnStartRaid(settings.playerSide);
        
        LeaderboardPlugin.Instance.CreateIconPlayer();
        LeaderboardPlugin.Instance.StartInRaidHeartbeat();
        Utils.Logger.LogDebugWarning("[State] Player started raid");
        PlayerHelper.Instance.LastDeathPosition = Vector3.zero;
        return true;
    }
}