using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

public class LaboratoryWork : IAuthorable<LaboratoryWork>, IIdentifiable
{
    public User Author { get; private set; }

    public Guid Id { get; }

    public int Points { get; }

    private string _name;

    private string _description;

    private string _evaluationCriteria;

    private Guid? _basedOnId;

    private LaboratoryWork(
        User author,
        string name,
        string description,
        string evaluationCriteria,
        int points,
        Guid? basedOnId)
    {
        Id = Guid.NewGuid();
        Author = author;
        _name = name;
        _description = description;
        _evaluationCriteria = evaluationCriteria;
        Points = points;
        _basedOnId = basedOnId;
    }

    public void Modify(LaboratoryWork modifiedObject)
    {
        ArgumentNullException.ThrowIfNull(modifiedObject);

        if (modifiedObject.Author != Author)
        {
            return;
        }

        _name = modifiedObject._name;
        _description = modifiedObject._description;
        _evaluationCriteria = modifiedObject._evaluationCriteria;
        _basedOnId = modifiedObject._basedOnId;
    }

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
            _name = other._name;
            _description = other._description;
            _evaluationCriteria = other._evaluationCriteria;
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
}