using DansDevTools.Routers.Internal;
using DansDevTools.Utils;
using DansDevTools.Utils.Config;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Utils;

namespace DansDevTools.Routers
{
    [Injectable(InjectionType.Singleton)]
    internal class RaidStateRouter : AbstractStaticRouter
    {
        private static readonly string[] _routeNames = ["client/match/local/start", "client/match/local/end"];

        public bool IsInRaid { get; private set; } = false;

        public RaidStateRouter(LoggingUtil logger, ConfigUtil config, JsonUtil jsonUtil) : base(_routeNames, logger, config, jsonUtil)
        {
            
        }

        public override ValueTask<string?> HandleRoute(string routeName, RequestData routerData)
        {
            switch (routeName)
            {
                case "client/match/local/start":
                    IsInRaid = true;
                    break;
                case "client/match/local/end":
                    IsInRaid = false;
                    break;
            }

            return new ValueTask<string?>(routerData.Output);
        }
    }
}
