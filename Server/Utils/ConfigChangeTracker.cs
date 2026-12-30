using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;

namespace DansDevTools.Utils;

public sealed class ConfigChangeTracker<T> where T : class, new()
{
    private static readonly PropertyInfo[] ConfigProperties = typeof(T)
        .GetProperties(BindingFlags.Instance | BindingFlags.Public)
        .Where(property => property.GetMethod is { IsPublic: true } && property.SetMethod is { IsPublic: true } && property.GetIndexParameters().Length == 0)
        .ToArray();

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ConfigChangeTracker(T current)
    {
        ArgumentNullException.ThrowIfNull(current);
        Current = current;
        _initial = Clone(current);
        Staged = Clone(current);
    }

    private readonly T _initial;

    public T Current { get; }

    public T Staged { get; private set; }

    public bool HasStagedChanges => ConfigProperties.Any(property => !PropertyValuesEqual(property, Staged, Current));

    public bool HasAppliedChangesFromInitial => ConfigProperties.Any(property => !PropertyValuesEqual(property, Current, _initial));

    public bool HasPendingChange<TValue>(Expression<Func<T, TValue>> propertySelector)
    {
        var property = GetProperty(propertySelector);
        return !PropertyValuesEqual(property, Staged, Current);
    }

    public bool SetStagedValue<TValue>(Expression<Func<T, TValue>> propertySelector, TValue value)
    {
        var property = GetProperty(propertySelector);
        var currentValue = property.GetValue(Staged);
        if (ValuesEqual(currentValue, value, property.PropertyType))
        {
            return false;
        }

        property.SetValue(Staged, value);
        return true;
    }

    public bool Undo<TValue>(Expression<Func<T, TValue>> propertySelector)
    {
        var property = GetProperty(propertySelector);
        var currentValue = property.GetValue(Current);
        if (ValuesEqual(property.GetValue(Staged), currentValue, property.PropertyType))
        {
            return false;
        }

        property.SetValue(Staged, CloneValue(currentValue, property.PropertyType));
        return true;
    }

    public void UndoAll()
    {
        Staged = Clone(Current);
    }

    public void Apply()
    {
        CopyProperties(Staged, Current);
    }

    private static T Clone(T source)
    {
        var clone = new T();
        CopyProperties(source, clone);
        return clone;
    }

    private static void CopyProperties(T source, T destination)
    {
        foreach (var property in ConfigProperties)
        {
            property.SetValue(destination, CloneValue(property.GetValue(source), property.PropertyType));
        }
    }

    private static bool PropertyValuesEqual(PropertyInfo property, T first, T second)
    {
        return ValuesEqual(property.GetValue(first), property.GetValue(second), property.PropertyType);
    }

    private static bool ValuesEqual(object? first, object? second, Type type)
    {
        if (ReferenceEquals(first, second))
        {
            return true;
        }

        if (first is null || second is null)
        {
            return false;
        }

        return JsonSerializer.Serialize(first, type, SerializerOptions) ==
               JsonSerializer.Serialize(second, type, SerializerOptions);
    }

    private static object? CloneValue(object? value, Type type)
    {
        if (value is null)
        {
            return null;
        }

        return JsonSerializer.Deserialize(JsonSerializer.Serialize(value, type, SerializerOptions), type, SerializerOptions);
    }

    private static PropertyInfo GetProperty<TValue>(Expression<Func<T, TValue>> propertySelector)
    {
        Expression body = propertySelector.Body;
        while (body is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } conversion)
        {
            body = conversion.Operand;
        }

        if (body is not MemberExpression { Member: PropertyInfo property } || property.DeclaringType?.IsAssignableFrom(typeof(T)) != true)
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
