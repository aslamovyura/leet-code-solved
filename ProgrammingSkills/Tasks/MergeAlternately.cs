using System.Text;

namespace ProgrammingSkills;

public class MergeAlternately
{
    public static string Run(string word1, string word2)
    {
        if (string.IsNullOrEmpty(word1)) return word2;
        if (string.IsNullOrEmpty(word2)) return word1;

        var sb = new StringBuilder();

        int p1 = 0;
        int p2 = 0;
        
        while(p1<word1.Length && p2<word2.Length)
        {
            sb.Append(word1[p1++]);
            sb.Append(word2[p2++]);
        }
        
        while(p1<word1.Length)
        {
            sb.Append(word1[p1++]);
        }

        while(p2<word2.Length)
        {
            sb.Append(word2[p2++]);
        }
        
        return sb.ToString();
    }
}
