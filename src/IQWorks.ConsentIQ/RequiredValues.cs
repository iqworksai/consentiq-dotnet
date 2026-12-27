using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json.Serialization;

namespace IQWorks.ConsentIQ;

/// <summary>
/// [JsonRequired] proves a key is present; on .NET 8 System.Text.Json still lets it hold null. This finds a
/// null in a deserialized generated model, nested ones included, where the model's generated
/// <c>NonNullFields</c> list says the key is never null.
/// </summary>
internal static class RequiredValues
{
    private const int MaxDepth = 32;

    private static readonly string GeneratedNamespace = typeof(Generated.Problem).Namespace!;

    private static readonly ConcurrentDictionary<Type, Member[]> Cache = new();

    private sealed record Member(string Name, PropertyInfo Property, bool NonNull);

    internal static string? FindNull(object value) => FindNull(value, string.Empty, 0);

    private static string? FindNull(object value, string path, int depth)
    {
        var type = value.GetType();
        if (depth > MaxDepth || !IsGenerated(type))
        {
            return null;
        }
        foreach (var member in Members(type))
        {
            var name = path + member.Name;
            var child = member.Property.GetValue(value);
            if (child is null)
            {
                if (member.NonNull)
                {
                    return name;
                }
                continue;
            }
            if (child is string)
            {
                continue;
            }
            if (child is IList list)
            {
                for (var i = 0; i < list.Count; i++)
                {
                    // The generated models declare no list with nullable items.
                    if (list[i] is not { } item)
                    {
                        return $"{name}[{i}]";
                    }
                    if (FindNull(item, $"{name}[{i}].", depth + 1) is { } inItem)
                    {
                        return inItem;
                    }
                }
                continue;
            }
            if (FindNull(child, name + ".", depth + 1) is { } nested)
            {
                return nested;
            }
        }
        return null;
    }

    private static bool IsGenerated(Type type) => type.IsClass && type.Namespace == GeneratedNamespace;

    private static Member[] Members(Type type) => Cache.GetOrAdd(type, static t =>
    {
        var nonNull = t.GetField("NonNullFields", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) as IReadOnlyList<string>
            ?? Array.Empty<string>();
        return t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => !p.PropertyType.IsValueType && p.GetCustomAttribute<JsonExtensionDataAttribute>() is null)
            .Select(p =>
            {
                var name = p.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? p.Name;
                return new Member(name, p, nonNull.Contains(name));
            })
            .ToArray();
    });
}
