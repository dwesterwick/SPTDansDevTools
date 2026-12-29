using DansDevTools.Helpers;
using DansDevTools.Utils;
using DansDevTools.Utils.ModIntegrityTests;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using System.Threading;
using System.Threading.Tasks;

namespace DansDevTools;

[Injectable(TypePriority = OnLoadOrder.Preload + DansDevTools_Server.LOAD_ORDER_OFFSET)]
public class DansDevTools_Server : IOnLoad
{
    public const int LOAD_ORDER_OFFSET = 1;

    public static ConfigUtil Config { get; private set; } = null!;

    private LoggingUtil _loggingUtil;
    private ConfigUtil _configUtil;
    private ModIntegrityTestingUtil _modIntegrityTestingUtil;

    public DansDevTools_Server(LoggingUtil loggingUtil, ConfigUtil configUtil, ModIntegrityTestingUtil modIntegrityTestingUtil)
    {
        _loggingUtil = loggingUtil;
        _configUtil = configUtil;
        _modIntegrityTestingUtil = modIntegrityTestingUtil;
        Config = configUtil;
    }

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        RunModIntegrityCheck();

        return Task.CompletedTask;
    }

    private void RunModIntegrityCheck()
    {
        _modIntegrityTestingUtil.AddTest<ClientLibraryExistsTest>(_configUtil);

        if (_modIntegrityTestingUtil.RunAllTestsAndVerifyAllPassed())
        {
            return;
        }

        _modIntegrityTestingUtil.LogAllFailureMessages();
        _loggingUtil.Error("Mod integrity check failed. Disabling mod.");

        _configUtil.CurrentConfig.DisableMod();
    }
}
