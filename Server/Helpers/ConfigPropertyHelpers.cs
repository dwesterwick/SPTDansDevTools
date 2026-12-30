using System.Reflection;
using System.Text.Json;

namespace DansDevTools.Helpers
{
    public static class ConfigPropertyHelpers
    {
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private static string Serialize(object? obj, Type type) => JsonSerializer.Serialize(obj, type, SerializerOptions);
        private static object? Deserialize(string text, Type type) => JsonSerializer.Deserialize(text, type, SerializerOptions);

        public static bool ValuesEqual<T>(this PropertyInfo property, T first, T second)
        {
            object? firstValue = property.GetValue(first);
            object? secondValue = property.GetValue(second);

            return property.PropertyType.ValuesEqual(firstValue, secondValue);
        }

        public static bool ValuesEqual(this Type type, object? first, object? second)
        {
            if (ReferenceEquals(first, second))
            {
                return true;
            }

            if (first is null || second is null)
            {
                return false;
            }

            string firstSerializedValue = Serialize(first, type);
            string secondSerializedValue = Serialize(second, type);

            return firstSerializedValue == secondSerializedValue;
        }

        public static object? Clone(this object? value, Type type)
        {
            if (value is null)
            {
                return null;
            }

            string serializedValue = Serialize(value, type);

            return Deserialize(serializedValue, type);
        }
    }
}
