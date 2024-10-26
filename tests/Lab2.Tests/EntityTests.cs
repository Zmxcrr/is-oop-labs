using Itmo.ObjectOrientedProgramming.Lab2.Core.Enums;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Models;
using Itmo.ObjectOrientedProgramming.Lab2.Services;
using Xunit;

namespace Lab2.Tests;

public class EntityTests
{
    public static User Author1 { get; } = new User("Author 1");

    private readonly User _author2 = new User("Author 2");
    private readonly BuilderFactory _builderFactory = new BuilderFactory(Author1);

    [Fact]
    public void ModifyingEntityByNonAuthor_ShouldNotChangeEntity()
    {
        var factory = new RepositoryFactory();

        Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces.IService<Subject> subjectRepo = factory.CreateSubjectRepository();
        Subject.SubjectBuilder subjectBuilder = _builderFactory.CreateSubjectBuilder();

        Subject subject = subjectBuilder
            .WithName("Original Subject")
            .WithAuthor(Author1)
            .WithCreditFormat(CreditFormat.Exam)
            .WithExamPoints(100)
            .WithLaboratoryWorks(new List<LaboratoryWork>())
            .WithLectureMaterials(new List<LectureMaterial>()).Build();

        subjectRepo.AddObject(subject);

        subjectRepo.ModifyObjectById(subject.Id, subjectBuilder
            .WithName("Modified Subject")
            .WithAuthor(_author2)
            .WithCreditFormat(CreditFormat.Exam)
            .WithExamPoints(100)
            .WithLaboratoryWorks(new List<LaboratoryWork>())
            .WithLectureMaterials(new List<LectureMaterial>()));

        Subject modifiedSubject = subjectRepo.GetObjectById(subject.Id);
        Assert.Equal(Author1, modifiedSubject.Author);
    }

    [Fact]
    public void CreatingEntityBasedOnExisting_ShouldContainOriginalId()
    {
        LectureMaterial.LectureMaterialBuilder lectureBuilder = _builderFactory.CreateLectureMaterialBuilder();
        LectureMaterial originalLecture = lectureBuilder
            .WithName("Original Lecture")
            .WithAuthor(Author1)
            .WithShortDescription("Original Description")
            .WithContent("Original Content").Build();

        LectureMaterial basedOnLecture = lectureBuilder
            .WithName("Based On Lecture")
            .WithAuthor(_author2)
            .WithShortDescription("Based On Description")
            .WithContent("Based On Content")
            .BasedOn(originalLecture).Build();

        Assert.Equal(originalLecture.Id, basedOnLecture.BasedOnId);
    }

    [Fact]
    public void CreatingSubjectWithIncorrectTotalPoints_ShouldThrowException()
    {
        LaboratoryWork.LaboratoryWorkBuilder laboratoryWorkBuilder = _builderFactory.CreateLaboratoryWorkBuilder();
        LaboratoryWork labWork =
            laboratoryWorkBuilder.WithName("Lab 1")
                .WithDescription("Description")
                .WithEvaluationCriteria("Criteria")
                .WithPoints(30)
                .Build();

        Subject.SubjectBuilder subjectBuilder = _builderFactory.CreateSubjectBuilder();

        Assert.Throws<ArgumentNullException>(() => subjectBuilder
            .WithName("Invalid Subject")
            .WithAuthor(Author1)
            .WithCreditFormat(CreditFormat.Exam)
            .WithExamPoints(50)
            .WithLaboratoryWorks(new List<LaboratoryWork> { labWork })
            .WithLectureMaterials(new List<LectureMaterial>())
            .Build());
    }
}