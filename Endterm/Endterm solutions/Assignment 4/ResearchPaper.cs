public class ResearchPaper
{
    public string Name { get; set; }
    public List<ResearchPaper> References { get; set; } = [];

    public ResearchPaper(string name)
    {
        Name = name;
    }
}