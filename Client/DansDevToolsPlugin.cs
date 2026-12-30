using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using Comfort.Common;
using DansDevTools.Patches;
using DansDevTools.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DansDevTools
{
    [BepInPlugin(ModInfo.GUID, ModInfo.MODNAME, ModInfo.MOD_VERSION)]
    internal class DansDevToolsPlugin : BasePlugin
    {
        private static ConfigWebSocketUtil? _configUpdateWebSocket = null;

        public static ConfigEntry<bool> GodMode = null!;
        public static ConfigEntry<bool> InfiniteStamina = null!;
        public static ConfigEntry<bool> InfiniteHydrationAndEnergy = null!;
        public static ConfigEntry<bool> DayTimeCultists = null!;

        public override void Load()
        {
            Log.LogInfo("Loading DansDevTools...");

            Singleton<LoggingUtil>.Create(new LoggingUtil(Log));
            Singleton<ConfigUtil>.Create(new ConfigUtil());

            if (Singleton<ConfigUtil>.Instance.CurrentConfig.Enabled)
            {
                Singleton<LoggingUtil>.Instance.LogInfo("Loading DansDevTools...enabled");

                InitWebSocket();

                new BotsControllerSetSettingsPatch().Enable();
                new GodModePatch().Enable();
                new IsDayByHourPatch().Enable();

                if (Singleton<ConfigUtil>.Instance.CurrentConfig.FreeLabyrinthAccess)
                {
                    new LabyrinthScavExfilPatch().Enable();
                }

                AddConfigOptions(Config);
            }

            Singleton<LoggingUtil>.Instance.LogInfo("Loading DansDevTools...done.");
        }

        private static void InitWebSocket()
        {
            _configUpdateWebSocket = new ConfigWebSocketUtil();
            _configUpdateWebSocket.Connect();

            UnityEngine.Application.quitting += OnApplicationQuitting;
        }

        private static void OnApplicationQuitting()
        {
            UnityEngine.Application.quitting -= OnApplicationQuitting;

            _configUpdateWebSocket?.Dispose();
            _configUpdateWebSocket = null;
        }

        private void AddConfigOptions(ConfigFile Config)
        {
            GodMode = Config.Bind("Cheats", "God Mode", false, "Ignores all damage");
            InfiniteStamina = Config.Bind("Cheats", "Infinite Stamina", false, "Infinite stamina");
            InfiniteHydrationAndEnergy = Config.Bind("Cheats", "Infinite Hydration and Energy", false, "No hydration or energy loss during raids");
            DayTimeCultists = Config.Bind("Gameplay Changes", "Daytime Cultists", false, "Allows Cultists to spawn during the day");
        }
    }
}
