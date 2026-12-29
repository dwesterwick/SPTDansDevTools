using DansDevTools.Helpers;
using SPTushonka.Common.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;

namespace DansDevTools.Utils
{
    internal static class ConfigUtil
    {
        private static Configuration.ModConfig? _currentConfig;
        public static Configuration.ModConfig CurrentConfig
        {
            get
            {
                if (_currentConfig == null)
                {
                    GetConfig();
                }

                return _currentConfig!;
            }
        }

        private static void GetConfig()
        {
            string routeName = SharedRouterHelpers.GetRoutePath("GetConfig");

            Configuration.ModConfig? configResponse = null;
            string json = RequestHandler.GetJson(routeName);
            
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(Configuration.ModConfig));

            using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                configResponse = serializer.ReadObject(stream) as Configuration.ModConfig;
            }

            if (configResponse == null)
            {
                throw new InvalidOperationException("Could not deserialize config file");
            }

            _currentConfig = configResponse;
        }
    }
}
