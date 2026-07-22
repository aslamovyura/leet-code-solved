namespace SumTwo;

public class RunningSum
{
    public static int[] Run(int[] nums) {

// Solution 1
        // var sum = new int[nums.Length];
        // sum[0] = nums[0];

        // for (var i = 1; i < nums.Length; i++){
        //     sum[i] += sum[i-1] + nums[i];
        // }

        // return sum;


// Solution 2
        var sum = new List<int>();
        foreach (var num in nums){
            sum.Add(sum.LastOrDefault() + num);
        }

        return [.. sum];

// Solution 3
        // return nums.SelectAggreage(n => sum += n).ToArray();
    }
}
