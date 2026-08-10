using DansDevTools.Services.Internal;
using DansDevTools.Utils;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Config;

namespace DansDevTools.Services;

[Injectable(TypePriority = OnLoadOrder.Preload + DansDevTools_Server.LOAD_ORDER_OFFSET)]
public class ModifySPTConfigService : AbstractService
{
    private LocationConfig _locationConfig;
    private WeatherConfig _weatherConfig;

    public ModifySPTConfigService(LoggingUtil logger, ConfigUtil config, LocationConfig locationConfig, WeatherConfig weatherConfig) : base(logger, config)
    {
        _locationConfig = locationConfig;
        _weatherConfig = weatherConfig;
    }

    protected override void OnLoadIfModIsEnabled()
    {
        if (Config.CurrentConfig.FullLengthScavRaids)
        {
            ForceFullLengthScavRaids();
        }

        if (Config.CurrentConfig.SeasonAlwaysSummer)
        {
            ForceSummer();
        }
    }

    private void ForceFullLengthScavRaids()
    {
        foreach (ScavRaidTimeLocationSettings? settings in _locationConfig.ScavRaidTimeSettings.Maps.Values)
        {
            if (settings == null)
            {
                continue;
            }

            settings.ReducedChancePercent = 0;
        }

        Logger.Info("Forced full-length Scav raids for all locations");
    }

    private void ForceSummer()
    {
        _weatherConfig.OverrideSeason = SPTarkov.Server.Core.Models.Enums.Season.SUMMER;
        Logger.Info("Forcing summer season");
    }
}
