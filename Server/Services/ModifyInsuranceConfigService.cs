using DansDevTools.Services.Internal;
using DansDevTools.Utils;
using DansDevTools.Utils.Config;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Config;

namespace DansDevTools.Services
{
    [Injectable(TypePriority = OnLoadOrder.Preload + DansDevTools_Server.LOAD_ORDER_OFFSET)]
    public class ModifyInsuranceConfigService : AbstractService
    {
        private InsuranceConfig _insuranceConfig;

        public ModifyInsuranceConfigService(LoggingUtil logger, ConfigUtil config, InsuranceConfig insuranceConfig) : base(logger, config)
        {
            _insuranceConfig = insuranceConfig;
        }

        protected override void OnLoadIfModIsEnabled()
        {
            RemoveTraderInsuranceReturnTimes();
            GuaranteeTraderInsuranceReturns();
        }

        private void RemoveTraderInsuranceReturnTimes()
        {
            if (!Config.CurrentConfig.FastInsuranceReturns)
            {
                return;
            }

            _insuranceConfig.ReturnTimeOverrideSeconds = 1;
            Logger.Info($"Enabled fast insurance returns");
        }

        private void GuaranteeTraderInsuranceReturns()
        {
            if (!Config.CurrentConfig.GuaranteedInsuranceReturns)
            {
                return;
            }

            _insuranceConfig.SimulateItemsBeingTaken = false;
            Logger.Info($"Enabled guaranteed insurance returns");
        }
    }
}
