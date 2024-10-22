using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Builders;

public class LaboratoryWorkBuilder : IBuilder<LaboratoryWork>
{
    private User? _author;

    private Guid? _basedOnId;

    private string? _description;

    private string? _evaluationCriteria;

    private string? _name;

    private int? _points;

    public LaboratoryWorkBuilder WithAuthor(User? author)
    {
        _author = author;
        return this;
    }

    public LaboratoryWorkBuilder WithName(string? name)
    {
        _name = name;
        return this;
    }

    public LaboratoryWorkBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    public LaboratoryWorkBuilder WithEvaluationCriteria(string? criteria)
    {
        _evaluationCriteria = criteria;
        return this;
    }

    public LaboratoryWorkBuilder WithPoints(int? points)
    {
        _points = points;
        return this;
    }

    public LaboratoryWorkBuilder BasedOn(LaboratoryWork other)
    {
        _name = other.Name;
        _description = other.Description;
        _evaluationCriteria = other.EvaluationCriteria;
        _points = other.Points;
        _basedOnId = other.Id;
        return this;
    }

    public LaboratoryWork Build()
    {
        return new LaboratoryWork(
            _author ?? throw new ArgumentNullException(),
            _name ?? throw new ArgumentNullException(),
            _description ?? throw new ArgumentNullException(),
            _evaluationCriteria ?? throw new ArgumentNullException(),
            _points ?? throw new ArgumentNullException(),
            _basedOnId);
    }
}