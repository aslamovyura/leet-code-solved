namespace ProgrammingSkills;

public class FindTheDifference
{
    public static char Run(string s, string t) {
        
        if (s.Length == 0) return t[0];

        var dict = new Dictionary<char, int>();
        foreach (var k in s)
        {
            if (dict.ContainsKey(k))
            {
                dict[k]++;
                continue;
            }

            dict[k] = 1;
        }

        foreach (var k in t)
        {
            if (!dict.ContainsKey(k)) return k;
            if (dict[k] == 0) return k;

            dict[k]--;
        }

        return t[0];
    }
}
