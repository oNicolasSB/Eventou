namespace Eventou.Modules.Events.Domain;

public class Event : Entity
{
    public string Name { get; private set; } = string.Empty;
    public DateTime Date { get; private set; }
    protected Event() { }

    public Event(string name, DateTime date)
    {
        Name = name;
        Date = date;
    }
}
