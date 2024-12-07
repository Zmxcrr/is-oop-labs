using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileMove;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;

public class DestinationMovePathHandler : CommandPartHandler
{
    protected internal DestinationMovePathHandler(BaseCommandBuilder builder) : base(builder) { }

    public override CommandParseResult Handle(IEnumerator<string> iterator)
    {
        if (!iterator.MoveNext())
            return new CommandParseResult.WrongSyntax("Path to file is missing");
        ((FileMoveCommandBuilder)Builder).SetDestinationPath(iterator.Current);

        while (iterator.MoveNext())
        {
            return new CommandParseResult.WrongSyntax($"Unknown token {iterator.Current}");
        }

        return Next?.Handle(iterator) ?? GetBuildResult();
    }
}