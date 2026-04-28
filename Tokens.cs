public enum TokenType
{
    Valid,
    SyntaxError
}

public class ParseResult
{
    public string Expression { get; set; }
    public TokenType Result   { get; set; }
}
