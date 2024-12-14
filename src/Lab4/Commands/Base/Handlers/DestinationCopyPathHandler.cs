using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileCopy;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;

public class DestinationCopyPathHandler : CommandPartHandler
{
    protected internal DestinationCopyPathHandler(BaseCommandBuilder builder) : base(builder) { }

    public override CommandParseResult Handle(IEnumerator<string> iterator)
    {
        if (!iterator.MoveNext())
            return new CommandParseResult.WrongSyntax("Path to file is missing");
        ((FileCopyCommandBuilder)Builder).SetDestinationPath(iterator.Current);

        while (iterator.MoveNext())
        {
            return new CommandParseResult.WrongSyntax($"Unknown token {iterator.Current}");
        }

        return Next?.Handle(iterator) ?? GetBuildResult();
    }
}