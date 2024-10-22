using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Builders;

public class EducationalProgramBuilder : IBuilder<EducationalProgram>
{
    private User? _author;

    private string? _name;

    private Dictionary<int, List<Subject>>? _subjectsBySemester;

    public EducationalProgramBuilder WithAuthor(User? author)
    {
        _author = author;
        return this;
    }

    public EducationalProgramBuilder WithName(string? name)
    {
        _name = name;
        return this;
    }

    public EducationalProgramBuilder AddSubject(Subject subject, int semester)
    {
        if (_subjectsBySemester == null)
        {
            _subjectsBySemester = new Dictionary<int, List<Subject>>();
        }
        else if (!_subjectsBySemester.ContainsKey(semester))
        {
            _subjectsBySemester[semester] = new List<Subject>();
        }

        _subjectsBySemester[semester].Add(subject);
        return this;
    }

    public EducationalProgramBuilder WithSubjects(Dictionary<int, List<Subject>> subjects)
    {
        if (_subjectsBySemester == null)
        {
            _subjectsBySemester = subjects;
        }
        else
        {
            foreach (KeyValuePair<int, List<Subject>> kvp in subjects)
            {
                _subjectsBySemester[kvp.Key] = new List<Subject>(kvp.Value);
            }
        }

        return this;
    }

    public EducationalProgram Build()
    {
        return new EducationalProgram(
            _author ?? throw new ArgumentNullException(),
            _name ?? throw new ArgumentNullException(),
            _subjectsBySemester ?? throw new ArgumentNullException());
    }
}