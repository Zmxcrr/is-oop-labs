namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public abstract record SectionResult
{
    public sealed record Success(double Time) : SectionResult();

    public sealed record Failure(string Message) : SectionResult();
}