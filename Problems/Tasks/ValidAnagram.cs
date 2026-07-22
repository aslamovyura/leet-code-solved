public static class ValidAnagram {
    public static bool IsAnagram(string s, string t) {

        if (s == null &&  t == null) return true;
        if (s.Length != t.Length) return false;

        var freqs = new int[26];
        for (int i = 0; i<s.Length; i++)
        {
            freqs[(s[i]-'a')]++;
            freqs[t[i]-'a']--;
        }

        return freqs.SequenceEqual(new int[26]);
    }
}