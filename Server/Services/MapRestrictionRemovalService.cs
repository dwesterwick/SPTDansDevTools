using DansDevTools.Helpers;
using DansDevTools.Services.Internal;
using DansDevTools.Utils;
using DansDevTools.Utils.Config;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace DansDevTools.Services;

[Injectable(TypePriority = OnLoadOrder.Preload + DansDevTools_Server.LOAD_ORDER_OFFSET)]
public class MapRestrictionRemovalService : AbstractService
{
    private const string LABS_ID = "laboratory";
    private const string LABYRINTH_ID = "labyrinth";
    private const string ICEBRAKER_ID = "icebreaker";
    private const string TERMINAL_ID = "terminal";

    private LocationTable _locationTable;
    private LocationConfig _locationConfig = null!;

    public MapRestrictionRemovalService(LoggingUtil logger, ConfigUtil config, LocationTable locationTable, LocationConfig locationConfig) : base(logger, config)
    {
        _locationTable = locationTable;
        _locationConfig = locationConfig;
    }

    protected override void OnLoadIfModIsEnabled()
    {
        if (Config.CurrentConfig.FreeLabsAccess)
        {
            RemoveRestrictions(LABS_ID);
        }

        if (Config.CurrentConfig.FreeLabyrinthAccess)
        {
            RemoveRestrictions(LABYRINTH_ID);
        }

        if (Config.CurrentConfig.FreeIcebreakerAccess)
        {
            RemoveRestrictions(ICEBRAKER_ID);
        }

        if (Config.CurrentConfig.FreeTerminalAccess)
        {
            RemoveRestrictions(TERMINAL_ID);
        }
    }

    private void RemoveRestrictions(string locationId)
    {
        Location location = _locationTable.GetAndVerifyLocation(locationId);
        location.Base.Enabled = true;
        location.Base.EnableCoop = true;
        location.Base.Locked = false;
        location.Base.LockedByQuest = false;
        location.Base.Access = null;
        location.Base.AccessKeys = [];
        location.Base.AccessKeysPvE = [];
        location.Base.DisabledForScav = false;

        Logger.Info($"Removed restrictions for {locationId}");
    }
}
