namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public abstract record TravelResult()
{
    public sealed record Success(double Time) : TravelResult();

    public sealed record Failure(string Message) : TravelResult();
}