using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList;

public class TreeListCommandBuilder : IBuilder
{
    private readonly char _verticalSymbol;
    private readonly char _horizontalSymbol;
    private readonly char _crossSymbol;
    private readonly char _cornerSymbol;
    private int _depth;

    public TreeListCommandBuilder(
        char verticalSymbol = '|',
        char horizontalSymbol = '-',
        char crossSymbol = '|',
        char cornerSymbol = '`')
    {
        _depth = 1;
        _verticalSymbol = verticalSymbol;
        _horizontalSymbol = horizontalSymbol;
        _crossSymbol = crossSymbol;
        _cornerSymbol = cornerSymbol;
    }

    public TreeListCommandBuilder Reset()
    {
        _depth = 1;
        return this;
    }

    public TreeListCommandBuilder SetDepth(int depth)
    {
        _depth = depth;
        return this;
    }

    public CommandBuildResult Build()
    {
        if (_depth <= 0)
            return new CommandBuildResult.Fail("Depth can not be less than 1");

        return new CommandBuildResult.Success(
            new TreeListCommand(
                _depth,
                _verticalSymbol,
                _horizontalSymbol,
                _crossSymbol,
                _cornerSymbol));
    }
}