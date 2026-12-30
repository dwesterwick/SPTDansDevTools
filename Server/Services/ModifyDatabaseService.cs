using DansDevTools.Helpers;
using DansDevTools.Services.Internal;
using DansDevTools.Utils;
using DansDevTools.Utils.Config;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace DansDevTools.Services;

[Injectable(TypePriority = OnLoadOrder.Preload + DansDevTools_Server.LOAD_ORDER_OFFSET)]
public class ModifyDatabaseService : AbstractService
{
    private LocationTable _locationTable;
    private GlobalTable _globalTable;

    public ModifyDatabaseService
    (
        LoggingUtil logger,
        ConfigUtil config,
        LocationTable locationTable,
        GlobalTable globalTable
    ) : base(logger, config)
    {
        _locationTable = locationTable;
        _globalTable = globalTable;
    }

    protected override void OnLoadIfModIsEnabled()
    {
        SetMinLevelForFlea(Config.CurrentConfig.MinLevelForFlea);
        ResetScavCooldownTime(Config.CurrentConfig.ScavCooldownTime);

        if (Config.CurrentConfig.AlwaysHaveAirdrops)
        {
            ForceAirdropsWhenRaidsStart();
        }

        if (Config.CurrentConfig.BossesAlwaysSpawn)
        {
            ForceBossesToAlwaysSpawn();
        }
    }

    private void SetMinLevelForFlea(int level)
    {
        _globalTable.Configuration.RagFair.MinUserLevel = level;
        Logger.Info($"Set min level for flea market to {level}");
    }

    private void ResetScavCooldownTime(int maxTime)
    {
        int currentCooldownTime = _globalTable.Configuration.SavagePlayCooldown;
        if (currentCooldownTime < maxTime)
        {
            return;
        }

        _globalTable.Configuration.SavagePlayCooldown = maxTime;
        Logger.Info($"Reset Scav cooldown time to {maxTime}");
    }

    private void ForceAirdropsWhenRaidsStart()
    {
        foreach (Location location in _locationTable.EnumerateLocations())
        {
            if ((location.Base?.AirdropParameters == null) || (location.Base.AirdropParameters.Count == 0))
            {
                continue;
            }

            AirdropParameter? firstAirdrop = location.Base.AirdropParameters.First();
            if (firstAirdrop == null)
            {
                continue;
            }

            firstAirdrop.MinimumPlayersCountToSpawnAirdrop = 1;
            firstAirdrop.PlaneAirdropChance = 1;
            firstAirdrop.PlaneAirdropStartMin = 5;
            firstAirdrop.PlaneAirdropStartMax = 10;
        }

        Logger.Info("Forced airdrops to spawn at the start of every raid on all valid locations");
    }

    public void ForceBossesToAlwaysSpawn()
    {
        foreach (Location location in _locationTable.EnumerateLocations())
        {
            if (location.Base?.BossLocationSpawn == null)
            {
                continue;
            }

            foreach (BossLocationSpawn bossSpawn in location.Base.BossLocationSpawn)
            {
                bossSpawn.BossChance = 100;
            }
        }

        Logger.Info("Forced bosses to always spawn on all locations");
    }
}