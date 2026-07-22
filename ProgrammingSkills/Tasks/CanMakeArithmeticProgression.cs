using System.Net.Http.Headers;

namespace ProgrammingSkills;

public class CanMakeArithmeticProgression
{
    public static bool Run(int[] arr) {
        
        if (arr.Length == 2) return true;

        Array.Sort(arr);

        var delta = arr[1] - arr[0];
        for (int i = 2; i < arr.Length; i++){
            if ((arr[i] - arr[i-1]) != delta) return false;
        }

        return true;
    }
}
