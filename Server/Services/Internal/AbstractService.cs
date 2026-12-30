using DansDevTools.Helpers;
using DansDevTools.Utils;
using DansDevTools.Utils.Config;
using SPTarkov.Server.Core.DI;

namespace DansDevTools.Services.Internal;

public abstract class AbstractService : IOnLoad
{
    public static List<AbstractService> AllServices = new List<AbstractService>();

    protected LoggingUtil Logger { get; private set; } = null!;
    protected ConfigUtil Config { get; private set; } = null!;

    private static bool _modDisabledMessageLogged = false;

    public AbstractService(LoggingUtil logger, ConfigUtil config)
    {
        Logger = logger;
        Config = config;

        AllServices.Add(this);
    }

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        if (Config.CurrentConfig.IsModEnabled())
        {
            OnLoadIfModIsEnabled();
        }
        else
        {
            LogModDisabledMessage();
        }

        return Task.CompletedTask;
    }

    protected abstract void OnLoadIfModIsEnabled();

    private void LogModDisabledMessage()
    {
        if (_modDisabledMessageLogged)
        {
            return;
        }

        Logger.Info(ModInfo.MODNAME + " is disabled.");

        _modDisabledMessageLogged = true;
    }
}
