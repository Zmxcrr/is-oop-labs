using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

public class LectureMaterial : IAuthorable<LectureMaterial>, IIdentifiable
{
    public User Author { get; private set; }

    public Guid Id { get; }

    internal Guid? BasedOnId { get; private set; }

    private string _name;

    private string _shortDescription;

    private string _content;

    private LectureMaterial(
        User author,
        string name,
        string shortDescription,
        string content,
        Guid? basedOnId)
    {
        Id = Guid.NewGuid();
        Author = author;
        _name = name;
        _shortDescription = shortDescription;
        _content = content;
        BasedOnId = basedOnId;
    }

    public void Modify(LectureMaterial modifiedObject)
    {
        ArgumentNullException.ThrowIfNull(modifiedObject);

        if (modifiedObject.Author != Author)
        {
            return;
        }

        _name = modifiedObject._name;
        _shortDescription = modifiedObject._shortDescription;
        _content = modifiedObject._content;
        BasedOnId = modifiedObject.BasedOnId;
    }

    public class LectureMaterialBuilder : IBuilder<LectureMaterial>
    {
        private User? _author;

        private string? _name;

        private string? _shortDescription;

        private string? _content;

        private Guid? _basedOnId;

        public LectureMaterialBuilder WithAuthor(User? author)
        {
            _author = author;
            return this;
        }

        public LectureMaterialBuilder WithName(string? name)
        {
            _name = name;
            return this;
        }

        public LectureMaterialBuilder WithShortDescription(string? description)
        {
            _shortDescription = description;
            return this;
        }

        public LectureMaterialBuilder WithContent(string? content)
        {
            _content = content;
            return this;
        }

        public LectureMaterialBuilder BasedOn(LectureMaterial other)
        {
            _name = other._name;
            _shortDescription = other._shortDescription;
            _content = other._content;
            _basedOnId = other.Id;
            return this;
        }

        public LectureMaterial Build()
        {
            return new LectureMaterial(
                _author ?? throw new ArgumentNullException(),
                _name ?? throw new ArgumentNullException(),
                _shortDescription ?? throw new ArgumentNullException(),
                _content ?? throw new ArgumentNullException(),
                _basedOnId);
        }
    }
}