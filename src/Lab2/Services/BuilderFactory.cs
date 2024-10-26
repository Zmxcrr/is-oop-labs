using Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Services;

public class BuilderFactory
{
    private readonly User _currentUser;

    public BuilderFactory(User user)
    {
        _currentUser = user;
    }

    public Subject.SubjectBuilder CreateSubjectBuilder()
    {
        return new Subject.SubjectBuilder().WithAuthor(_currentUser);
    }

    public LaboratoryWork.LaboratoryWorkBuilder CreateLaboratoryWorkBuilder()
    {
        return new LaboratoryWork.LaboratoryWorkBuilder().WithAuthor(_currentUser);
    }

    public LectureMaterial.LectureMaterialBuilder CreateLectureMaterialBuilder()
    {
        return new LectureMaterial.LectureMaterialBuilder().WithAuthor(_currentUser);
    }

    public EducationalProgram.EducationalProgramBuilder CreepEducationalProgramBuilder()
    {
        return new EducationalProgram.EducationalProgramBuilder().WithAuthor(_currentUser);
    }
}