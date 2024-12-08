namespace Common.Graphics.Svg.Attributes;

[AttributeUsage(AttributeTargets.Field)]
public sealed class ViewBoxAttribute(string viewBox) : Attribute
{
    public string ViewBox { get; } = viewBox;
}
