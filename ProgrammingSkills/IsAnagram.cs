using System.Collections.Specialized;

namespace ProgrammingSkills;

public class IsAnagram
{
    public static bool Run(string s, string t) {

        var sArray = s.ToCharArray();
        var tArray = t.ToCharArray();

        Array.Sort(sArray);
        Array.Sort(tArray);

        return sArray.SequenceEqual(tArray);
    }
}
