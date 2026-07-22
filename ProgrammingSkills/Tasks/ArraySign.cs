namespace ProgrammingSkills;

public class ArraySign
{
    public static int Run(int[] nums) {
        
        var negative = 0;
        foreach (var num in nums){
            if (num == 0) return 0;

            if (num < 0) negative ++;
        }

        return (negative % 2) == 0 ? 1 : -1;
    }
}
