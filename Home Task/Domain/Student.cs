namespace Domain;

public class Student : Person
{
    private readonly List<string> _courses = new();
    private readonly List<int> _grades = new();

    public int CourseCount => _courses.Count;

    public Student() { }

    public Student(string name, string address) : base(name, address)
    {
    }

    public override string ToString()
    {
        return $"Student: {Name} {Address}";
    }

    public void AddGroup(string course, int grade)
    {
        _courses.Add(course);
        _grades.Add(grade);
    }

    public void PrintGroup()
    {
        for (int i = 0; i < _courses.Count; i++)
        {
            Console.WriteLine(_courses[i] + " : " + _grades[i]);
        }
    }

    public double GetAverage()
    {
        if (_grades.Count == 0)
        {
            return 0;
        }

        double sum = 0;
        foreach (var grade in _grades)
        {
            sum += grade;
        }
        return sum / _grades.Count;
    }
}
