using Itmo.ObjectOrientedProgramming.Lab2.Services;

namespace Lab2.Tests;

public class RepositoryFactoryFixture
{
    public RepositoryFactory Factory { get; }

    public RepositoryFactoryFixture()
    {
        Factory = new RepositoryFactory();
    }
}