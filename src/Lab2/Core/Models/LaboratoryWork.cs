using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

public class LaboratoryWork : IAuthorable<LaboratoryWork>, IIdentifiable
{
    public User Author { get; private set; }

    public Guid Id { get; }

    internal int Points { get; }

    internal string Name { get; private set; }

    internal string Description { get; private set; }

    internal string EvaluationCriteria { get; private set; }

    internal Guid? BasedOnId { get; private set; }

    internal LaboratoryWork(
        User author,
        string name,
        string description,
        string evaluationCriteria,
        int points,
        Guid? basedOnId)
    {
        Id = Guid.NewGuid();
        Author = author;
        Name = name;
        Description = description;
        EvaluationCriteria = evaluationCriteria;
        Points = points;
        BasedOnId = basedOnId;
    }

    public void Modify(LaboratoryWork modifiedObject)
    {
        ArgumentNullException.ThrowIfNull(modifiedObject);

        if (modifiedObject.Author != Author)
        {
            return;
        }

        Name = modifiedObject.Name;
        Description = modifiedObject.Description;
        EvaluationCriteria = modifiedObject.EvaluationCriteria;
        BasedOnId = modifiedObject.BasedOnId;
    }
}