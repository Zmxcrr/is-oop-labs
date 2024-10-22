using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

public class User : IIdentifiable
{
    public Guid Id { get; }

    public string Name { get; }

    public User(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
    }
}