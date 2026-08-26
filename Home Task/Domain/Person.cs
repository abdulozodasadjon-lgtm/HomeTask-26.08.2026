namespace Domain;

public class Person
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public Person() { }

    public Person(string name, string address)
    {
        Name = name;
        Address = address;
    }+

    public string GetName()
    {
        return Name;
    }

    public string GetAddress()
    {
        return Address;
    }

    public void SetAddress(string address)
    {
        Address = address;
    }

    public override string ToString()
    {
        return $"{Name} {Address}";
    }
}
