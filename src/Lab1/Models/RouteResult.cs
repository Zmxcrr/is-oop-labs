namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public abstract record RouteResult()
{
    public sealed record Success(double Time) : RouteResult();

    public sealed record Failure(string Message) : RouteResult();
}