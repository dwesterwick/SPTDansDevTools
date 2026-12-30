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
            RemoveLabsRestrictions();
        }

        if (Config.CurrentConfig.FreeLabyrinthAccess)
        {
            RemoveLabyrinthRestrictions();
        }
    }

    private void RemoveLabsRestrictions()
    {
        Location labsLocation = _locationTable.GetAndVerifyLocation(LABS_ID);
        labsLocation.Base.AccessKeys = [];
        labsLocation.Base.DisabledForScav = false;

        Logger.Info($"Removed restrictions for {LABS_ID}");
    }

    private void RemoveLabyrinthRestrictions()
    {
        Location labsLocation = _locationTable.GetAndVerifyLocation(LABYRINTH_ID);
        labsLocation.Base.Enabled = true;
        labsLocation.Base.AccessKeys = [];
        labsLocation.Base.DisabledForScav = false;

        Logger.Info($"Removed restrictions for {LABYRINTH_ID}");
    }
}
