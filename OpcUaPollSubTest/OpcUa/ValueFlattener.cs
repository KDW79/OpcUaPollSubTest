using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.Serialization;
using Opc.Ua;

namespace OpcUaPollSubTest.OpcUa;

/// <summary>struct/array를 펼친 뒤의 말단 값 하나. Path는 "Hour", "Time.Min", "[2]" 같은 형태.</summary>
public sealed record ElementValue(string Path, object? Value);

public sealed class FlattenResult
{
    public required List<ElementValue> Elements { get; init; }

    /// <summary>항목이 너무 많아 <see cref="ValueFlattener.MaxElements"/>에서 잘렸는지 여부.</summary>
    public bool Truncated { get; init; }

    /// <summary>부모 행의 Value 칸에 보여 줄 요약 문자열.</summary>
    public required string Summary { get; init; }
}

/// <summary>
/// 읽은 값이 struct 또는 array이면 말단 항목들로 펼친다. 중첩된 struct/array도 끝까지 펼친다.
/// 일반 스칼라 값이면 null을 반환한다.
/// </summary>
public static class ValueFlattener
{
    public const int MaxElements = 200;
    private const int MaxDepth = 4;

    private static readonly HashSet<string> ExcludedProperties = ["TypeId", "BinaryEncodingId", "XmlEncodingId", "JsonEncodingId"];

    private static readonly ConcurrentDictionary<Type, (string Name, PropertyInfo Property)[]> FieldCache = new();

    public static FlattenResult? TryFlatten(object? value)
    {
        value = Unwrap(value);
        if (!IsComposite(value)) return null;

        var list = new List<ElementValue>();
        bool truncated = false;
        Walk(value, "", 0, list, ref truncated);

        return new FlattenResult
        {
            Elements = list,
            Truncated = truncated,
            Summary = Describe(value!, list.Count, truncated)
        };
    }

    /// <summary>스칼라 값을 화면에 보여 줄 문자열로 바꾼다.</summary>
    public static string FormatLeaf(object? value)
    {
        // 서버가 struct를 보냈는데 타입 정의를 못 읽어 바이트로만 받은 경우
        if (value is ExtensionObject { Body: byte[] raw })
            return $"Byte[{raw.Length}] (디코딩 불가)";

        return Unwrap(value)?.ToString() ?? "(null)";
    }

    private static void Walk(object? value, string path, int depth, List<ElementValue> list, ref bool truncated)
    {
        value = Unwrap(value);

        if (depth < MaxDepth && IsComposite(value))
        {
            foreach (var (suffix, child) in Children(value!))
            {
                if (list.Count >= MaxElements)
                {
                    truncated = true;
                    return;
                }

                Walk(child, path + suffix, depth + 1, list, ref truncated);
                if (truncated) return;
            }
            return;
        }

        if (list.Count >= MaxElements)
        {
            truncated = true;
            return;
        }
        list.Add(new ElementValue(path.TrimStart('.'), value));
    }

    /// <summary>타입 정의를 몰라 디코딩하지 못한 struct(ExtensionObject의 Body가 byte[] 등)인지 여부.</summary>
    private static bool IsOpaque(object? value) =>
        value is ExtensionObject extension && extension.Body is not IEncodeable;

    private static object? Unwrap(object? value)
    {
        for (int i = 0; i < 4; i++)
        {
            if (value is Variant variant) value = variant.Value;
            else if (value is ExtensionObject extension && !IsOpaque(extension)) value = extension.Body;
            else break;
        }
        return value;
    }

    /// <summary>배열(T[])이거나 OPC UA 컬렉션(UInt32Collection 등 List 계열)이면 true. (string은 IList가 아니다.)</summary>
    private static bool IsSequence(object? value) =>
        value is System.Collections.IList;

    private static bool IsComposite(object? value) =>
        IsSequence(value) || IsStructure(value);

    private static bool IsStructure(object? value) =>
        value is IEncodeable
        && value is not ExtensionObject
        && value is not (LocalizedText or QualifiedName or NodeId or ExpandedNodeId or StatusCode or Uuid or DiagnosticInfo);

    private static List<(string Suffix, object? Value)> Children(object value)
    {
        var result = new List<(string, object?)>();

        if (value is System.Collections.IList sequence)
        {
            int index = 0;
            foreach (var item in sequence)
                result.Add(($"[{index++}]", item));
            return result;
        }

        foreach (var (name, property) in GetFields(value.GetType()))
        {
            object? child;
            try { child = property.GetValue(value); }
            catch { child = null; }
            result.Add(("." + name, child));
        }
        return result;
    }

    private static (string Name, PropertyInfo Property)[] GetFields(Type type) =>
        FieldCache.GetOrAdd(type, static t =>
        {
            var all = t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                // 동적 struct의 공통 부모(BaseComplexType)가 가진 속성은 필드가 아니므로 제외한다.
                .Where(p => p.DeclaringType != typeof(Opc.Ua.Client.ComplexTypes.BaseComplexType))
                .ToArray();

            // 동적으로 만들어진 struct 필드는 DataMember로 표시되어 있고 Order가 정의 순서다.
            var annotated = all
                .Select(p => (Property: p, Member: p.GetCustomAttribute<DataMemberAttribute>()))
                .Where(x => x.Member != null)
                .OrderBy(x => x.Member!.Order)
                .Select(x => (Name: x.Member!.Name ?? x.Property.Name, x.Property))
                .ToArray();
            if (annotated.Length > 0) return annotated;

            return all
                .Where(p => !ExcludedProperties.Contains(p.Name))
                .Select(p => (p.Name, p))
                .ToArray();
        });

    private static string Describe(object value, int leafCount, bool truncated)
    {
        if (value is System.Collections.IList sequence)
        {
            var type = sequence.GetType();
            string elementType = type.GetElementType()?.Name
                ?? (type.IsGenericType ? type.GetGenericArguments()[0].Name : "Array");
            return $"{elementType}[{sequence.Count}]";
        }

        string count = truncated ? $"{leafCount}+" : leafCount.ToString();
        return $"{value.GetType().Name} ({count}개 항목)";
    }
}
