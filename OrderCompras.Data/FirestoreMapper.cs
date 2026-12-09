
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace OrdenCompras.Data;

public static class FirestoreMapper
{
    public static JsonObject ToFirestore<T>(T entity)
    {
        var fields = new JsonObject();

        foreach (var property in typeof(T).GetProperties())
        {
            if (property.Name == "Id")
                continue;

            string fieldName = property.Name == "UsuarioNombre"
                ? "usuario"
                : JsonNamingPolicy.CamelCase.ConvertName(property.Name);

            var value = property.GetValue(entity);

            if (value == null)
                continue;

            fields[fieldName] = ConvertToFirestoreValue(value);
        }

        return new JsonObject
        {
            ["fields"] = fields
        };
    }

    public static T FromFirestore<T>(JsonElement document)
        where T : new()
    {
        var entity = new T();

        if (!document.TryGetProperty("fields", out var fields))
            return entity;

        foreach (var property in typeof(T).GetProperties())
        {
            string fieldName = property.Name == "UsuarioNombre"
                ? "usuario"
                : JsonNamingPolicy.CamelCase.ConvertName(property.Name);

            if (fields.TryGetProperty(fieldName, out var field))
            {
                var value = ConvertFromFirestoreValue(field, property.PropertyType);
                property.SetValue(entity, value);
            }
        }

        if (document.TryGetProperty("name", out var name))
        {
            var fullName = name.GetString() ?? "";
            var id = fullName.Split('/').Last();

            typeof(T).GetProperty("Id")?.SetValue(entity, id);
        }

        return entity;
    }

    private static JsonObject ConvertToFirestoreValue(object value)
    {
        return value switch
        {
            string s => new JsonObject { ["stringValue"] = s },
            bool b => new JsonObject { ["booleanValue"] = b },
            int i => new JsonObject { ["integerValue"] = i.ToString() },
            long l => new JsonObject { ["integerValue"] = l.ToString() },
            double d => new JsonObject { ["doubleValue"] = d },
            float f => new JsonObject { ["doubleValue"] = f },
            DateTime date => new JsonObject
            {
                ["timestampValue"] = date.ToUniversalTime().ToString("O")
            },
            _ => throw new NotSupportedException(
                $"Tipo no soportado por Firestore: {value.GetType().Name}")
        };
    }

    private static object? ConvertFromFirestoreValue(
        JsonElement field,
        Type targetType)
    {
        if (field.TryGetProperty("stringValue", out var s))
            return s.GetString();

        if (field.TryGetProperty("booleanValue", out var b))
            return b.GetBoolean();

        if (field.TryGetProperty("integerValue", out var i))
        {
            var number = long.Parse(i.GetString()!, CultureInfo.InvariantCulture);
            return targetType == typeof(int) ? checked((int)number) : number;
        }

        if (field.TryGetProperty("doubleValue", out var d))
            return d.GetDouble();

        if (field.TryGetProperty("timestampValue", out var timestamp))
            return DateTime.Parse(
                timestamp.GetString()!,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind);

        return null;
    }
}
