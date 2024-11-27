using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.FileOutput;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileShow;

public class FileShowLink : CommandChainLinkBase
{
    private readonly FileShowCommandBuilder _builder;

    public FileShowLink(FileShowCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        IEnumerator<string> iterator = tokens.GetEnumerator();

        if (!iterator.MoveNext() || !iterator.Current.Equals("file", StringComparison.OrdinalIgnoreCase))
            return base.Handle(tokens);

        if (!iterator.MoveNext() || !iterator.Current.Equals("show", StringComparison.OrdinalIgnoreCase))
            return base.Handle(tokens);

        if (!iterator.MoveNext())
            return new CommandParseResult.WrongSyntax("Specified path required");

        FileShowCommandBuilder builder = _builder.Reset();
        builder.SetPathToFile(iterator.Current);

        while (iterator.MoveNext())
        {
            string flag = iterator.Current;
            if (!iterator.MoveNext())
                return new CommandParseResult.WrongSyntax($"Flag {flag} parameter missing");

            if (flag.Equals("-m", StringComparison.OrdinalIgnoreCase))
            {
                builder.SetOutputMode(new ConsoleFileOutput());
            }
            else
            {
                return new CommandParseResult.WrongSyntax($"Unsupported flag {flag}");
            }
        }

        return builder.Build() switch
        {
            CommandBuildResult.Success success => new CommandParseResult.Success(success.Command),
            CommandBuildResult.Fail fail => new CommandParseResult.WrongSyntax(fail.ErrorMessage),
            _ => throw new ArgumentException("Unexpected case"),
        };
    }
}