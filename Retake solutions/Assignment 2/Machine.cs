// Do not modify this ifle

abstract class Machine
{
    public string Name { get; }
    public List<string> Incidents { get; private set; } = [];

    public Machine(string name) => Name = name;

    public void AddIncident(string description) => Incidents.Add(description);
}