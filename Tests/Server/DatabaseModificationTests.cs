using DansDevTools.Helpers;
using DansDevTools.Server.Internal;
using DansDevTools.Services;
using DansDevTools.Utils;
using SPTarkov.Common.Models.Logging;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DansDevTools.Server
{
    public class DatabaseModificationTests
    {
        private ISptLogger<DansDevTools_Server> _logger;
        private LoggingUtil _loggingUtil;
        private MockConfigUtil _configUtil;

        private ModHelper _modHelper = null!;
        private LocationTable _locationTable = null!;
        private GlobalTable _globalTable = null!;

        private ModifyDatabaseService _modifyDatabaseService = null!;

        [SetUp]
        public void Setup()
        {
            RunFromSptInstallDirectoryService.RunFromSptInstallDirectory(LoadSptDependencies);

            _logger = new MockLogger<DansDevTools_Server>();
            _configUtil = new MockConfigUtil(_modHelper);
            _loggingUtil = new LoggingUtil(_logger);

            _modifyDatabaseService = new ModifyDatabaseService(_loggingUtil, _configUtil, _locationTable, _globalTable);
        }

        [Test]
        public void VerifyBossSpawnChanceModifications()
        {
            _modifyDatabaseService.ForceBossesToAlwaysSpawn();

            foreach (Location location in _locationTable.EnumerateLocations())
            {
                if (location.Base?.BossLocationSpawn == null)
                {
                    continue;
                }

                foreach (SPTarkov.Server.Core.Models.Eft.Common.BossLocationSpawn bossSpawn in location.Base.BossLocationSpawn)
                {
                    Assert.AreEqual(bossSpawn.BossChance, 100);
                }
            }
        }

        private void LoadSptDependencies()
        {
            _modHelper = DI.GetInstance().GetService<ModHelper>();
            _locationTable = DI.GetInstance().GetService<LocationTable>();
            _globalTable = DI.GetInstance().GetService<GlobalTable>();
        }
    }
}
