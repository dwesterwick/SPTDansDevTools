using DansDevTools.Helpers;
using DansDevTools.Routers.Internal;
using DansDevTools.Utils;
using DansDevTools.Utils.Config;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Utils;
using System.Diagnostics;

namespace DansDevTools.Routers
{
    [Injectable(InjectionType.Singleton)]
    internal class ConfigRouter : AbstractStaticRouter
    {
        private static readonly string[] _routeNames = [ "GetConfig" ];

        public ConfigRouter(LoggingUtil logger, ConfigUtil config, JsonUtil jsonUtil) : base(_routeNames, logger, config, jsonUtil)
        {
            
        }

        public override bool ShouldCreateRoutes() => true;

        public override ValueTask<string?> HandleRoute(string routeName, RequestData routerData)
        {
            string json = ConfigHelpers.Serialize(Config.CurrentConfig);
            return new ValueTask<string?>(json);
        }
    }
}
