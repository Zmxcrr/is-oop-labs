using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

public class LectureMaterial : IAuthorable<LectureMaterial>, IIdentifiable
{
    public User Author { get; private set; }

    public Guid Id { get; }

    internal string Name { get; private set; }

    internal string ShortDescription { get; private set; }

    internal string Content { get; private set; }

    internal Guid? BasedOnId { get; private set; }

    internal LectureMaterial(
        User author,
        string name,
        string shortDescription,
        string content,
        Guid? basedOnId)
    {
        Id = Guid.NewGuid();
        Author = author;
        Name = name;
        ShortDescription = shortDescription;
        Content = content;
        BasedOnId = basedOnId;
    }

    public void Modify(LectureMaterial modifiedObject)
    {
        ArgumentNullException.ThrowIfNull(modifiedObject);

        if (modifiedObject.Author != Author)
        {
            return;
        }

        Name = modifiedObject.Name;
        ShortDescription = modifiedObject.ShortDescription;
        Content = modifiedObject.Content;
        BasedOnId = modifiedObject.BasedOnId;
    }
}