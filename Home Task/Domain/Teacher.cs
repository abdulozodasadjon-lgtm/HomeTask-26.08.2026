namespace Domain;

public class Teacher : Person
{
    private readonly List<string> _courses = new();

    public int CourseCount => _courses.Count;
    public IReadOnlyList<string> Courses => _courses;

    public Teacher() { }

    public Teacher(string name, string address) : base(name, address)
    {
    }

    public bool AddCourse(string course)
    {
        if (_courses.Contains(course))
        {
            return false;
        }
        _courses.Add(course);
        return true;
    }

    public bool RemoveCourse(string course)
    {
        return _courses.Remove(course);
    }

    public override string ToString()
    {
        return $"Teacher: {Name} {Address}";
    }
}
