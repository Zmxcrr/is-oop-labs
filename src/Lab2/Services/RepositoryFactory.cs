using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Services;

public class RepositoryFactory
{
    private static readonly Lazy<RepositoryFactory> _instance = new Lazy<RepositoryFactory>(() => new RepositoryFactory());

    public static RepositoryFactory Instance => _instance.Value;

    internal RepositoryFactory() { }

    // Subject
    public IService<Subject> CreateSubjectRepository()
    {
        return new GenericRepository<Subject>();
    }

    public IService<Subject> CreateSubjectRepository(IList<Subject> objects)
    {
        return new GenericRepository<Subject>(objects);
    }

    // LaboratoryWork
    public IService<LaboratoryWork> CreateLaboratoryWorkRepository()
    {
        return new GenericRepository<LaboratoryWork>();
    }

    public IService<LaboratoryWork> CreateLaboratoryWorkRepository(IList<LaboratoryWork> objects)
    {
        return new GenericRepository<LaboratoryWork>(objects);
    }

    // LectureMaterial
    public IService<LectureMaterial> CreateLectureMaterialRepository()
    {
        return new GenericRepository<LectureMaterial>();
    }

    public IService<LectureMaterial> CreateLectureMaterialRepository(IList<LectureMaterial> objects)
    {
        return new GenericRepository<LectureMaterial>(objects);
    }

    // EducationalProgram
    public IService<EducationalProgram> CreateEducationalProgramRepository()
    {
        return new GenericRepository<EducationalProgram>();
    }

    public IService<EducationalProgram> CreateEducationalProgramRepository(IList<EducationalProgram> objects)
    {
        return new GenericRepository<EducationalProgram>(objects);
    }
}