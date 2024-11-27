using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.BaseClasses;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileCopy;

public class FileCopyLink : CommandChainLinkBase
{
    private readonly FileCopyCommandBuilder _builder;

    public FileCopyLink(FileCopyCommandBuilder builder)
    {
        _builder = builder;
    }

    public override CommandParseResult Handle(IEnumerable<string> tokens)
    {
        using IEnumerator<string> iterator = tokens.GetEnumerator();

        if (!iterator.MoveNext() || !iterator.Current.Equals("file", StringComparison.OrdinalIgnoreCase))
            return base.Handle(tokens);

        if (!iterator.MoveNext() || !iterator.Current.Equals("copy", StringComparison.OrdinalIgnoreCase))
            return base.Handle(tokens);

        FileCopyCommandBuilder builder = _builder.Reset();
        if (!iterator.MoveNext())
            return new CommandParseResult.WrongSyntax("Source path is missing");
        builder.SetPathToFile(iterator.Current);

        if (!iterator.MoveNext())
            return new CommandParseResult.WrongSyntax("Destination path is missing");
        builder.SetDestinationPath(iterator.Current);

        while (iterator.MoveNext())
        {
            return new CommandParseResult.WrongSyntax($"Unknown token {iterator.Current}");
        }

        return builder.Build() switch
        {
            CommandBuildResult.Success success => new CommandParseResult.Success(success.Command),
            CommandBuildResult.Fail fail => new CommandParseResult.WrongSyntax(fail.ErrorMessage),
            _ => throw new ArgumentException("Unexpected case"),
        };
    }
}