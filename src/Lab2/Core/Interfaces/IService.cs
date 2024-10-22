using Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

public interface IService<T>
    where T : IAuthorable<T>
{
    T GetObjectById(Guid id);

    T? FindObjectById(Guid id);

    void ModifyObjectById(Guid id, IBuilder<T> modifyBuilder);

    T CreateObject(User author, IBuilder<T> createBuilder);
}