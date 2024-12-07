using Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.ConnectionCommands.Connect;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.ConnectionCommands.Disconnect;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileCopy;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileDelete;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileMove;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileRename;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.FileCommands.FileShow;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeGoto;
using Itmo.ObjectOrientedProgramming.Lab4.Commands.TreeCommands.TreeList;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.DirectoryDrivers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.FileOutput;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.PathDrivers;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;
using System.Reflection;
using Xunit;

namespace Lab4.Tests;

public class ParserTests
{
    private const string TestPath = "C:\\TestFolder\\";
    private const string TestFile = "test.txt";
    private const string NewFolder = "C:\\NewFolder\\";

    private readonly ICommandChainLink _commandChain;

    public ParserTests()
    {
        _commandChain = new ConnectionLink(new ConnectCommandBuilder())
            .SetNext(new DisconnectLink(new DisconnectCommandBuilder()))
            .SetNext(new FileDeleteLink(new FileDeleteCommandBuilder()))
            .SetNext(new FileCopyLink(new FileCopyCommandBuilder()))
            .SetNext(new FileMoveLink(new FileMoveCommandBuilder()))
            .SetNext(new FileShowLink(new FileShowCommandBuilder()))
            .SetNext(new FileRenameLink(new FileRenameCommandBuilder()))
            .SetNext(new TreeGotoLink(new TreeGotoCommandBuilder()))
            .SetNext(new TreeListLink(new TreeListCommandBuilder()));
    }

    public static TheoryData<string, ICommand> CommandTestCases => new()
    {
        {
            $"connect {TestPath} -m local",
            new ConnectLocalCommand(TestPath, new LocalDirectoryDriver(), new LocalPathDriver())
        },
        {
            "disconnect",
            new DisconnectCommand()
        },
        {
            $"file copy {TestPath}{TestFile} \"{NewFolder}\"",
            new FileCopyCommand($"{TestPath}{TestFile}", NewFolder)
        },
        {
            $"file delete {TestPath}{TestFile}",
            new FileDeleteCommand($"{TestPath}{TestFile}")
        },
        {
            $"file move {TestPath}{TestFile} {NewFolder}",
            new FileMoveCommand($"{TestPath}{TestFile}", NewFolder)
        },
        {
            $"file rename {TestPath}{TestFile} NewName.txt",
            new FileRenameCommand($"{TestPath}{TestFile}", "NewName.txt")
        },
        {
            $"file show {TestPath}{TestFile} -m local",
            new FileShowCommand($"{TestPath}{TestFile}", new ConsoleFileOutput())
        },
        {
            "tree goto Folder\\test\\",
            new TreeGotoCommand("Folder\\test\\")
        },
        {
            "tree list -d 5",
            new TreeListCommand(5, '|', '-', '|', '`')
        },
    };

    [Theory]
    [MemberData(nameof(CommandTestCases))]
    public void ParseCommand_ShouldSucceed_WhenInputIsValid(string input, ICommand expectedCommand)
    {
        CommandParseResult result = _commandChain.Handle(InputLineParser.TryParse(input));

        CommandParseResult.Success success = Assert.IsType<CommandParseResult.Success>(result);
        ICommand actualCommand = success.Command;

        Assert.True(actualCommand.GetType().IsInstanceOfType(expectedCommand));

        FieldInfo[] fields = actualCommand.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic);
        foreach (FieldInfo field in fields)
        {
            object? actualValue = field.GetValue(actualCommand);
            object? expectedValue = field.GetValue(expectedCommand);

            if (actualValue is null)
                continue;

            Assert.Equal(expectedValue?.ToString(), actualValue.ToString());
        }
    }
}