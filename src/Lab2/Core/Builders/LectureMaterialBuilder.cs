using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Builders;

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
        _name = other.Name;
        _shortDescription = other.ShortDescription;
        _content = other.Content;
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