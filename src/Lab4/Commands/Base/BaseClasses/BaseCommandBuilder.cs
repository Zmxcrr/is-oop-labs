using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;

public abstract class BaseCommandBuilder : IBuilder
{
    private protected string? Path { get; set; }

    public virtual BaseCommandBuilder Reset()
    {
        Path = null;
        return this;
    }

    public BaseCommandBuilder SetPathToFile(string path)
    {
        Path = path;
        return this;
    }

    public abstract CommandBuildResult Build();
}