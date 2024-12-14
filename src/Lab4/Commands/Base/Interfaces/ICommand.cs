using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Results;
using Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;

namespace Itmo.ObjectOrientedProgramming.Lab4.Commands.Base.Interfaces;

public interface ICommand
{
    CommandExecutionResult Execute(FileSystemContext context);
}