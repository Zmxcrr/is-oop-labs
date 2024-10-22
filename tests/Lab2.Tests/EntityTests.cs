using Itmo.ObjectOrientedProgramming.Lab2.Core.Builders;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Enums;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Models;
using Itmo.ObjectOrientedProgramming.Lab2.Services;
using Xunit;

namespace Lab2.Tests;

public class EntityTests : IClassFixture<RepositoryFactoryFixture>
{
    private readonly RepositoryFactory _factory;
    private readonly User _author1 = new User("Author 1");
    private readonly User _author2 = new User("Author 2");

    public EntityTests(RepositoryFactoryFixture fixture)
    {
        _factory = fixture.Factory;
    }

    [Fact]
    public void ModifyingEntityByNonAuthor_ShouldNotChangeEntity()
    {
        Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces.IService<Subject> subjectRepo = _factory.CreateSubjectRepository();
        Subject subject = subjectRepo.CreateObject(_author1, new SubjectBuilder()
            .WithName("Original Subject")
            .WithAuthor(_author1)
            .WithCreditFormat(CreditFormat.Exam)
            .WithExamPoints(100)
            .WithLaboratoryWorks(new List<LaboratoryWork>())
            .WithLectureMaterials(new List<LectureMaterial>()));

        subjectRepo.ModifyObjectById(subject.Id, new SubjectBuilder()
            .WithName("Modified Subject")
            .WithAuthor(_author2)
            .WithCreditFormat(CreditFormat.Exam)
            .WithExamPoints(100)
            .WithLaboratoryWorks(new List<LaboratoryWork>())
            .WithLectureMaterials(new List<LectureMaterial>()));

        Subject modifiedSubject = subjectRepo.GetObjectById(subject.Id);
        Assert.Equal("Original Subject", modifiedSubject.Name);
        Assert.Equal(_author1, modifiedSubject.Author);
    }

    [Fact]
    public void CreatingEntityBasedOnExisting_ShouldContainOriginalId()
    {
        Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces.IService<LectureMaterial> lectureRepo = _factory.CreateLectureMaterialRepository();
        LectureMaterial originalLecture = lectureRepo.CreateObject(_author1, new LectureMaterialBuilder()
            .WithName("Original Lecture")
            .WithAuthor(_author1)
            .WithShortDescription("Original Description")
            .WithContent("Original Content"));

        LectureMaterial basedOnLecture = lectureRepo.CreateObject(_author2, new LectureMaterialBuilder()
            .WithName("Based On Lecture")
            .WithAuthor(_author2)
            .WithShortDescription("Based On Description")
            .WithContent("Based On Content")
            .BasedOn(originalLecture));

        Assert.Equal(originalLecture.Id, basedOnLecture.BasedOnId);
    }

    [Fact]
    public void CreatingSubjectWithIncorrectTotalPoints_ShouldThrowException()
    {
        Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces.IService<Subject> subjectRepo = _factory.CreateSubjectRepository();
        var labWork = new LaboratoryWork(_author1, "Lab 1", "Description", "Criteria", 30, null);

        Assert.Throws<ArgumentNullException>(() => subjectRepo.CreateObject(_author1, new SubjectBuilder()
            .WithName("Invalid Subject")
            .WithAuthor(_author1)
            .WithCreditFormat(CreditFormat.Exam)
            .WithExamPoints(50)
            .WithLaboratoryWorks(new List<LaboratoryWork> { labWork })
            .WithLectureMaterials(new List<LectureMaterial>())));
    }
}