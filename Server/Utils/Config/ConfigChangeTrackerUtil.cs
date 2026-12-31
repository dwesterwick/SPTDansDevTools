using DansDevTools.Configuration;
using DansDevTools.Helpers;
using DansDevTools.Server.Ws;
using DansDevTools.Services.Internal;
using SPTarkov.DI.Annotations;
using System.Linq.Expressions;
using System.Reflection;

namespace DansDevTools.Utils.Config;

[Injectable(InjectionType.Singleton)]
public class ConfigChangeTrackerUtil
{
    private static PropertyInfo[] _configProperties = Array.Empty<PropertyInfo>();
    private static PropertyInfo[] ConfigProperties
    {
        get
        {
            if (_configProperties.Length == 0)
            {
                _configProperties = GetConfigProperties();
            }

            return _configProperties;
        }
    }

    private LoggingUtil _logger;
    private ConfigUtil _configUtil;
    private WebSocketHandler _wsHandler;

    private ModConfig _initial;
    public ModConfig Current => _configUtil.CurrentConfig;
    public ModConfig Staged { get; private set; }

    public bool HasStagedChanges => ConfigProperties.Any(property => !property.ValuesEqual(Staged, Current));
    public bool HasAppliedChangesFromInitial => ConfigProperties.Any(property => !property.ValuesEqual(Current, _initial));

    public ConfigChangeTrackerUtil(LoggingUtil logger, ConfigUtil configUtil, WebSocketHandler wsHandler)
    {
        _logger = logger;
        _configUtil = configUtil;
        _wsHandler = wsHandler;

        Staged = Clone(Current);
        _initial = Clone(Current);
    }

    public async Task ApplyStagedChanges()
    {
        CopyProperties(Staged, Current);
        await _wsHandler.BroadcastConfigUpdateAsync();

        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        foreach (AbstractService service in AbstractService.AllServices)
        {
            await service.OnLoadAsync(cancellationTokenSource.Token);
        }
    }

    public void SaveChangesToDisk()
    {
        _configUtil.SaveConfigToDisk();
        _initial = Clone(Current);
    }

    public bool HasPendingChange(string propertyName)
    {
        var property = GetProperty(propertyName);
        return !property.ValuesEqual(Staged, Current);
    }

    public bool HasPendingChange<TValue>(Expression<Func<ModConfig, TValue>> propertySelector)
    {
        var property = GetProperty(propertySelector);
        return !property.ValuesEqual(Staged, Current);
    }

    public bool SetStagedValue<TValue>(Expression<Func<ModConfig, TValue>> propertySelector, TValue value)
    {
        var property = GetProperty(propertySelector);
        var currentValue = property.GetValue(Staged);
        if (property.PropertyType.ValuesEqual(currentValue, value))
        {
            return false;
        }

        property.SetValue(Staged, value);
        return true;
    }

    public bool Undo(string propertyName)
    {
        var property = GetProperty(propertyName);
        var currentValue = property.GetValue(Current);
        if (property.PropertyType.ValuesEqual(property.GetValue(Staged), currentValue))
        {
            return false;
        }

        property.SetValue(Staged, currentValue.Clone(property.PropertyType));
        return true;
    }

    public bool Undo<TValue>(Expression<Func<ModConfig, TValue>> propertySelector)
    {
        var property = GetProperty(propertySelector);
        var currentValue = property.GetValue(Current);
        if (property.PropertyType.ValuesEqual(property.GetValue(Staged), currentValue))
        {
            return false;
        }

        property.SetValue(Staged, currentValue.Clone(property.PropertyType));
        return true;
    }

    public void UndoAllStagedChanges()
    {
        Staged = Clone(Current);
    }

    private static ModConfig Clone(ModConfig source)
    {
        var clone = new ModConfig();
        CopyProperties(source, clone);
        return clone;
    }

    private static void CopyProperties(ModConfig source, ModConfig destination)
    {
        foreach (var property in ConfigProperties)
        {
            property.SetValue(destination, property.GetValue(source).Clone(property.PropertyType));
        }
    }

    private static PropertyInfo[] GetConfigProperties() => typeof(ModConfig)
        .GetProperties(BindingFlags.Instance | BindingFlags.Public)
        .Where(property => property.GetMethod is { IsPublic: true } && property.SetMethod is { IsPublic: true } && property.GetIndexParameters().Length == 0)
        .ToArray();

    private static PropertyInfo GetProperty(string propertyName)
    {
        var property = typeof(ModConfig).GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
        if (property is null || !ConfigProperties.Contains(property))
        {
            throw new ArgumentException($"'{propertyName}' is not a public writable configuration property.", nameof(propertyName));
        }

        return property;
    }

    private static PropertyInfo GetProperty<TValue>(Expression<Func<ModConfig, TValue>> propertySelector)
    {
        Expression body = propertySelector.Body;
        while (body is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } conversion)
        {
            body = conversion.Operand;
        }

        if (body is not MemberExpression { Member: PropertyInfo property } || property.DeclaringType?.IsAssignableFrom(typeof(ModConfig)) != true)
        {
            throw new ArgumentException("The selector must directly reference a public configuration property.", nameof(propertySelector));
        }

        if (!ConfigProperties.Contains(property))
        {
            throw new ArgumentException($"Property '{property.Name}' is not a public writable configuration property.", nameof(propertySelector));
        }

        return property;
    }
}
