using Itmo.ObjectOrientedProgramming.Lab2.Core.Enums;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

public class Subject : IAuthorable<Subject>, IIdentifiable
{
    public User Author { get; private set; }

    public Guid Id { get; }

    internal string Name { get; private set; }

    internal IList<LaboratoryWork> LaboratoryWorks { get; }

    internal IList<LectureMaterial> LectureMaterials { get; private set; }

    internal CreditFormat CreditFormat { get; private set; }

    internal int ExamPoints { get; private set; }

    internal int MinimumCreditPoints { get; private set; }

    internal Guid? BasedOnId { get; private set; }

    public Subject(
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
}