namespace ProgrammingSkills;

public class StrStr
{
    public static int Run(string haystack, string needle) {
        
        return haystack.AsSpan().IndexOf(needle.AsSpan());
    }
}
