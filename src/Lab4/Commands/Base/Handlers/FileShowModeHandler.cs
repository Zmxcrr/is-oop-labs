using Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileShow;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.FileOutput;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;

public class FileShowModeHandler : CommandPartHandler
{
    protected internal FileShowModeHandler(FileShowCommandBuilder builder) : base(builder) { }

    public override CommandParseResult Handle(IEnumerator<string> iterator)
    {
        while (iterator.MoveNext())
        {
            string flag = iterator.Current;
            if (!iterator.MoveNext())
                return new CommandParseResult.WrongSyntax($"Flag {flag} parameter missing");

            if (flag.Equals("-m", StringComparison.OrdinalIgnoreCase))
            {
                ((FileShowCommandBuilder)Builder).SetOutputMode(new ConsoleFileOutput());
            }
            else
            {
                return new CommandParseResult.WrongSyntax($"Unsupported flag {flag}");
            }
        }

        return GetBuildResult();
    }
}