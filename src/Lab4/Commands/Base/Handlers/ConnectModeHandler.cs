using Itmo.ObjectOrientedProgramming.Lab4.Commands.ConnectionCommands.Connect;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;

public class ConnectModeHandler : CommandPartHandler
{
    protected internal ConnectModeHandler(ConnectCommandBuilder builder) : base(builder) { }

    public override CommandParseResult Handle(IEnumerator<string> iterator)
    {
        while (iterator.MoveNext())
        {
            string flag = iterator.Current;
            if (flag.Equals("-m", StringComparison.OrdinalIgnoreCase))
            {
                if (!iterator.MoveNext())
                    return new CommandParseResult.WrongSyntax("Specified connection mode required");

                ((ConnectCommandBuilder)Builder).SetConnectionMode(iterator.Current);
            }
            else
            {
                return new CommandParseResult.WrongSyntax($"Unknown flag {flag}");
            }
        }

        return GetBuildResult();
    }
}