namespace SumTwo;

public class TwoSum
{
    // public static int[] Run(int[] nums, int target) {
    //     for (var i=0; i < nums.Length; i++)
    //     {
    //         for (var j = i+1; j < nums.Length; j++)
    //         {
    //             if ((nums[i] + nums[j]) == target) return [i, j];
    //         }
    //     }

    //     return [];
    // }


    public static int[] Run(int[] nums, int target) {
        var dict = new Dictionary<int, int>();
        for (var i=0; i < nums.Length; i++)
        {            
            var diff = target - nums[i];
            int val = nums[i];

            if (dict.TryGetValue(diff, out int prevIndex))
                return [prevIndex, i];

            dict[val] = i;
        }

        return [];
    }
}


