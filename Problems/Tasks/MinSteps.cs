using System.Data;

namespace Problems;

public class MinSteps
{
    public static int Run(string s, string t) {
        
        var dictS = CreateDictionaryFrom(s);
        var dictT = CreateDictionaryFrom(t);

        var steps = 0;
        foreach (var key in dictS.Keys){
            var diff = dictS[key] - dictT.GetValueOrDefault(key, 0);
            if (diff > 0) steps += diff;
        }

        return steps;
    }

    private static Dictionary<char, int> CreateDictionaryFrom(string s){
        var dict = new Dictionary<char, int>();
        foreach (var c in s){
            if (dict.ContainsKey(c)){
                dict[c]++;
            }
            else{
                dict[c] = 1;
            }
        }

        return dict;
    }
}