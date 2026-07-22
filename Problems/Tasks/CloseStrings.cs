namespace Problems;

public class CloseStrings
{
    public static bool Run(string word1, string word2) {
        
        if (word1.Length != word2.Length) return false;

        var freq1 = CalculateLetterFrequenciesIn(word1);
        var freq2 = CalculateLetterFrequenciesIn(word2);

        for (var i = 0; i < freq1.Length; i++){
            if ((freq1[i] > 0) ^ (freq2[i] > 0)) return false;
        }

        Array.Sort(freq1);
        Array.Sort(freq2);

        return freq1.SequenceEqual(freq2);
    }

    private static int[] CalculateLetterFrequenciesIn(string word){
        var frequencies = new int[26];
        foreach (var letter in word){
            var idx = (int)letter - (int)'a';
            frequencies[idx]++;
        }

        return frequencies;
    }
}