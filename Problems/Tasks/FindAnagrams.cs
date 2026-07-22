public static class FindAnagrams
{
    public static IList<int> Run(string s, string p)
    {
        if (s == null || p == null) return [];
        if (p.Length > s.Length) return [];
        
        var indices = new List<int>();
        for (int i = 0; i<(s.Length - p.Length)+1; i++)
        {
            if (IsAnagram(s[i..(i+p.Length)], p)) 
                indices.Add(i);
        }

        return indices;
    }

    public static bool IsAnagram(string s, string p) {

        if (s == null &&  p == null) return true;
        if (s.Length != p.Length) return false;

        var freqs = new int[26];
        for (int i = 0; i<s.Length; i++)
        {
            freqs[s[i]-'a']++;
            freqs[p[i]-'a']--;
        }

        return freqs.SequenceEqual(new int[26]);
    }
}