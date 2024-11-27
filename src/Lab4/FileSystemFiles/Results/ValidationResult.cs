namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

public record ValidationResult
{
    private ValidationResult(string data)
    {
        Data = data ?? string.Empty;
    }

    public string Data { get; }

    public sealed record Success : ValidationResult
    {
        public Success(string data)
            : base(data) { }
    }

    public sealed record Fail : ValidationResult
    {
        public Fail(string data)
            : base(data) { }
    }
}