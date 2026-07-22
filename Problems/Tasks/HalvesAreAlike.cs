using Microsoft.VisualBasic;

namespace Problems;

public class HalvesAreAlike
{
    public static bool Run(string s) {

        var dict = new Dictionary<char, int>(){
            {'a', 0},
            {'e', 0},
            {'i', 0},
            {'o', 0},
            {'u', 0},
            {'A', 0},
            {'E', 0},
            {'I', 0},
            {'O', 0},
            {'U', 0},
        };

        var diff = 0;
        for (var i = 0; i < s.Length/2; i++){
            if (dict.ContainsKey(s[i])) diff++;

            int j = s.Length - i - 1;
            if (dict.ContainsKey(s[j])) diff--;
        }

        return diff == 0;
    }
}
