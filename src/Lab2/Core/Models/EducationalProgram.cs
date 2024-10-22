using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

public class EducationalProgram : IAuthorable<EducationalProgram>, IIdentifiable
{
    public User? Author { get; private set; }

    public Guid Id { get; }

    internal string Name { get; private set; }

    internal Dictionary<int, List<Subject>> SubjectsBySemester { get; private set; }

    internal EducationalProgram(User? author, string name, Dictionary<int, List<Subject>> subjectsBySemester)
    {
        Id = Guid.NewGuid();
        Author = author;
        Name = name;
        SubjectsBySemester = subjectsBySemester;
    }

    public void Modify(EducationalProgram modifiedObject)
    {
        ArgumentNullException.ThrowIfNull(modifiedObject);

        if (modifiedObject.Author != Author)
        {
            return;
        }

        Name = modifiedObject.Name;
        Author = modifiedObject.Author;
        SubjectsBySemester.Clear();
        foreach (KeyValuePair<int, List<Subject>> kvp in modifiedObject.SubjectsBySemester)
        {
            SubjectsBySemester[kvp.Key] = new List<Subject>(kvp.Value);
        }
    }
}