using Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Handlers;

public class TreeListDepthHandler : ICommandPartHandler
{
    private readonly TreeListCommandBuilder _builder;
    private ICommandPartHandler? _next;

    protected internal TreeListDepthHandler(TreeListCommandBuilder builder)
    {
        _builder = builder;
    }

    public ICommandPartHandler SetNext(ICommandPartHandler nextHandler)
    {
        if (_next is null)
            _next = nextHandler;
        else
            _next.SetNext(nextHandler);
        return this;
    }

    public CommandParseResult Handle(IEnumerator<string> iterator)
    {
        while (iterator.MoveNext())
        {
            string flag = iterator.Current;
            if (flag.Equals("-d", StringComparison.OrdinalIgnoreCase))
            {
                if (!iterator.MoveNext())
                    return new CommandParseResult.WrongSyntax($"Flag {flag} parameter missing");

                if (int.TryParse(iterator.Current, out int value))
                {
                    _builder.SetDepth(value);
                    return _next?.Handle(iterator) ?? GetBuildResult();
                }
                else
                {
                    return new CommandParseResult.WrongSyntax($"Integer value expected as {flag} parameter");
                }
            }
        }

        return new CommandParseResult.WrongSyntax($"Flag parameter missing");
    }

    protected CommandParseResult GetBuildResult()
    {
        return _builder.Build() switch
        {
            CommandBuildResult.Success success => new CommandParseResult.Success(success.Command),
            CommandBuildResult.Fail fail => new CommandParseResult.WrongSyntax(fail.ErrorMessage),
            _ => throw new ArgumentException("Unexpected case"),
        };
    }
}