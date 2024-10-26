namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

public interface IService<T>
    where T : IAuthorable<T>
{
    T GetObjectById(Guid id);

    T? FindObjectById(Guid id);

    void ModifyObjectById(Guid id, IBuilder<T> modifyBuilder);

    void AddObject(T obj);
}