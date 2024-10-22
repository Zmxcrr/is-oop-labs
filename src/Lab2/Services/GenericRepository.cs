using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Services;

public class GenericRepository<T> : IService<T>
    where T : IIdentifiable, IAuthorable<T>
{
    private readonly List<T> _repository;

    public GenericRepository()
    {
        _repository = new List<T>();
    }

    public IList<T> GetAll()
    {
        return _repository;
    }

    public GenericRepository(IList<T> repository)
    {
        this._repository = repository.ToList();
    }

    public T GetObjectById(Guid id)
    {
        return _repository.Single(x => x.Id.Equals(id));
    }

    public T? FindObjectById(Guid id)
    {
        return _repository.SingleOrDefault(x => x.Id.Equals(id));
    }

    public void ModifyObjectById(Guid id, IBuilder<T> modifyBuilder)
    {
        T? modifiedObj = FindObjectById(id);

        if (modifiedObj is not null)
        {
            T entity = modifyBuilder.Build();
            int objIndex = _repository.IndexOf(modifiedObj);
            _repository[objIndex].Modify(entity);
        }
    }

    public T CreateObject(User author, IBuilder<T> createBuilder)
    {
        T entity = createBuilder.Build();
        _repository.Add(entity);
        return entity;
    }
}