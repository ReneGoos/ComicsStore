namespace ComicsLibrary.Core;

[AttributeUsage(AttributeTargets.Field)]
public sealed class ShortNameAttribute(string shortName) : Attribute
{
    public string ShortName { get; } = shortName;
}