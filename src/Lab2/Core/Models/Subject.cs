using Itmo.ObjectOrientedProgramming.Lab2.Core.Enums;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Services;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

public class Subject : IAuthorable<Subject>, IIdentifiable
{
    public User Author { get; private set; }

    public Guid Id { get; }

    private string Name { get; set; }

    private IList<LaboratoryWork> LaboratoryWorks { get; }

    private IList<LectureMaterial> LectureMaterials { get; set; }

    private CreditFormat CreditFormat { get; set; }

    private int ExamPoints { get; set; }

    private int MinimumCreditPoints { get; set; }

    private Guid? BasedOnId { get; set; }

    private Subject(
        User author,
        string name,
        IList<LaboratoryWork> laboratoryWorks,
        IList<LectureMaterial> lectureMaterials,
        CreditFormat creditFormat,
        int examPoints,
        int minimumCreditPoints,
        Guid? basedOnId)
    {
        Id = Guid.NewGuid();
        Author = author;
        Name = name;
        LaboratoryWorks = laboratoryWorks;
        LectureMaterials = lectureMaterials;
        CreditFormat = creditFormat;
        ExamPoints = examPoints;
        MinimumCreditPoints = minimumCreditPoints;
        BasedOnId = basedOnId;
    }

    public void Modify(Subject modifiedObject)
    {
        ArgumentNullException.ThrowIfNull(modifiedObject);

        if (modifiedObject.Author != Author)
        {
            return;
        }

        Name = modifiedObject.Name;
        LectureMaterials = modifiedObject.LectureMaterials;
        CreditFormat = modifiedObject.CreditFormat;
        ExamPoints = modifiedObject.ExamPoints;
        MinimumCreditPoints = modifiedObject.MinimumCreditPoints;
        BasedOnId = modifiedObject.BasedOnId;
    }

    public class SubjectBuilder : IBuilder<Subject>
    {
        private User? _author;

        private string? _name;

        private IList<LaboratoryWork>? _laboratoryWorks;

        private IList<LectureMaterial>? _lectureMaterials;

        private CreditFormat? _creditFormat;

        private int? _examPoints;

        private int? _minimumCreditPoints;

        private Guid? _basedOnId;

        public SubjectBuilder WithAuthor(User? author)
        {
            _author = author;
            return this;
        }

        public SubjectBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public SubjectBuilder WithLaboratoryWorks(IList<LaboratoryWork> labs)
        {
            _laboratoryWorks = labs;
            return this;
        }

        public SubjectBuilder WithLaboratoryWorks(GenericRepository<LaboratoryWork> labs)
        {
            _laboratoryWorks = labs.GetAll() as IList<LaboratoryWork>;
            return this;
        }

        public SubjectBuilder WithLectureMaterials(GenericRepository<LectureMaterial> lectures)
        {
            _lectureMaterials = lectures.GetAll() as IList<LectureMaterial>;
            return this;
        }

        public SubjectBuilder WithLectureMaterials(IList<LectureMaterial> lectures)
        {
            _lectureMaterials = lectures;
            return this;
        }

        public SubjectBuilder WithCreditFormat(CreditFormat format)
        {
            _creditFormat = format;
            return this;
        }

        public SubjectBuilder WithExamPoints(int points)
        {
            if (_creditFormat != CreditFormat.Exam)
                throw new InvalidOperationException("Exam points can only be set for subjects with Exam credit format.");
            _examPoints = points;
            _minimumCreditPoints = 0;
            return this;
        }

        public SubjectBuilder WithMinimumCreditPoints(int points)
        {
            if (_creditFormat != CreditFormat.Credit)
                throw new InvalidOperationException("Minimum credit points can only be set for subjects with Credit credit format.");
            _minimumCreditPoints = points;
            _examPoints = 0;
            return this;
        }

        public SubjectBuilder BasedOn(Subject other)
        {
            _name = other.Name;
            _laboratoryWorks = other.LaboratoryWorks.ToList();
            _lectureMaterials = other.LectureMaterials.ToList();
            _creditFormat = other.CreditFormat;
            _examPoints = other.ExamPoints;
            _minimumCreditPoints = other.MinimumCreditPoints;
            _basedOnId = other.Id;
            return this;
        }

        public Subject Build()
        {
            if (_creditFormat == CreditFormat.Exam && !_examPoints.HasValue)
                throw new InvalidOperationException("Exam points must be set for subjects with Exam credit format.");
            if (_creditFormat == CreditFormat.Credit && !_minimumCreditPoints.HasValue)
                throw new InvalidOperationException("Minimum credit points must be set for subjects with Credit credit format.");

            if (_laboratoryWorks != null)
            {
                int totalPoints = _laboratoryWorks.Sum(lw => lw.Points) + (_examPoints ?? 0);
                if (totalPoints != 100)
                {
                    throw new ArgumentNullException();
                }
            }

            return new Subject(
                _author ?? throw new ArgumentNullException(),
                _name ?? throw new ArgumentNullException(),
                _laboratoryWorks ?? throw new ArgumentNullException(),
                _lectureMaterials ?? throw new ArgumentNullException(),
                _creditFormat ?? throw new ArgumentNullException(),
                _examPoints ?? throw new ArgumentNullException(),
                _minimumCreditPoints ?? throw new ArgumentNullException(),
                _basedOnId);
        }
    }
}