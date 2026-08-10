using SPTarkov.Common.Logger;
using SPTarkov.DI.Annotations;

namespace DansDevTools.Utils
{
    [Injectable(InjectionType.Singleton)]
    public class LoggingUtil(SptLogger<DansDevTools_Server> logger)
    {
        public void Debug(string message)
        {
            logger.Debug(GetLogPrefix() + message);
        }

        public void Info(string message)
        {
            logger.Info(GetLogPrefix() + message);
        }

        public void Warning(string message)
        {
            logger.Warning(GetLogPrefix() + message);
        }

        public void Error(string message)
        {
            logger.Error(GetLogPrefix() + message);
        }

        private string GetLogPrefix()
        {
            return $"[{ModInfo.MODNAME}] ";
        }
    }
}