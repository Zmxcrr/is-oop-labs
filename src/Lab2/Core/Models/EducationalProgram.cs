using Itmo.ObjectOrientedProgramming.Lab2.Core.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab2.Core.Models;

public class EducationalProgram : IAuthorable<EducationalProgram>, IIdentifiable
{
    public User? Author { get; private set; }

    public Guid Id { get; }

    private string Name { get; set; }

    private Dictionary<int, List<Subject>> SubjectsBySemester { get; set; }

    private EducationalProgram(User? author, string name, Dictionary<int, List<Subject>> subjectsBySemester)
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

    public EducationalProgramBuilder Builder => new EducationalProgramBuilder();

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
}