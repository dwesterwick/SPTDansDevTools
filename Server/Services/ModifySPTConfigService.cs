using DansDevTools.Services.Internal;
using DansDevTools.Utils;
using DansDevTools.Utils.Config;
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
        Logger.Warning("Scav raids are always full length in SPT 5.0");
    }

    private void ForceSummer()
    {
        _weatherConfig.OverrideSeason = SPTarkov.Server.Core.Models.Enums.Season.SUMMER;
        Logger.Info("Forcing summer season");
    }
}
