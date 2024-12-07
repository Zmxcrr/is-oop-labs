using Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileRename;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;

public class FileNameHandler : CommandPartHandler
{
    protected internal FileNameHandler(FileRenameCommandBuilder builder) : base(builder) { }

    public override CommandParseResult Handle(IEnumerator<string> iterator)
    {
        if (!iterator.MoveNext())
            return new CommandParseResult.WrongSyntax("Path to file is missing");
        ((FileRenameCommandBuilder)Builder).SetName(iterator.Current);

        while (iterator.MoveNext())
        {
            return new CommandParseResult.WrongSyntax($"Unknown token {iterator.Current}");
        }

        return Next?.Handle(iterator) ?? GetBuildResult();
    }
}