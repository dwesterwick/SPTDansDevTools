using DansDevTools.Helpers;
using Il2CppInterop.Runtime.Injection;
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
    internal class ConfigUtil : Il2CppSystem.Object
    {
        private Configuration.ModConfig? _currentConfig = null;
        public Configuration.ModConfig CurrentConfig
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

        public ConfigUtil(IntPtr pointer) : base(pointer)
        {

        }

        public ConfigUtil() : base(ClassInjector.DerivedConstructorPointer<ConfigUtil>())
        {
            ClassInjector.DerivedConstructorBody(this);
            ClassInjector.InvokeBaseConstructor<Il2CppSystem.Object>(this);
        }

        public void ReloadConfig()
        {
            _currentConfig = null;
            Configuration.ModConfig reloadedConfig = CurrentConfig;
        }

        private void GetConfig()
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
