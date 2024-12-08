namespace Common.Tools.Css;

public record CssString(string String, CssBuilder CssBuilder)
{
    public static implicit operator CssString(string str) => new(str, new());
    public static implicit operator string(CssString cssString) => cssString.ToString();
    public override string ToString() => String;
}
