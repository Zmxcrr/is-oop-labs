using Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

public interface IAuthorable<T>
{
    User? Author { get; }

    void Modify(T modifiedObject);
}