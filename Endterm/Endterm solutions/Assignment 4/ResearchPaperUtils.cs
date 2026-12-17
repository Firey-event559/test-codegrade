public static class ResearchPaperUtils
{
    public static bool Search(ResearchPaper paper, string name)
    {
        if (paper == null) { return false; }
        if (paper.Name == name) { return true; }
        if (paper.References.Count == 0) { return false; }

        foreach (var reference in paper.References)
        {
            if (Search(reference, name))
                return true;
        }

        return false;
    }

    public static int DeepCountReferences(ResearchPaper paper)
    {
        if (paper == null || paper.References.Count == 0)
            return 0;

        int count = 0;
        foreach (var reference in paper.References)
        {
            if (reference != null)
            {
                count++;
                count += DeepCountReferences(reference);            
            }
        }

        return count;
    }   
}