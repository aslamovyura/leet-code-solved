namespace Problems;

public class LargestDivisibleSubset
{
    public static IList<int> Run(int[] nums) {

        Array.Sort(nums);

        int n = nums.Length;
        int[] dp = new int[n];
        int[] prevIndex = new int[n];
        int maxIndex = 0;

        for (int i = 0; i < n; i++) {
            dp[i] = 1;
            prevIndex[i] = -1;
            for (int j = i - 1; j >= 0; j--) {
                if (nums[i] % nums[j] == 0 && dp[i] < dp[j] + 1) {
                    dp[i] = dp[j] + 1;
                    prevIndex[i] = j;
                }
            }
            if (dp[i] > dp[maxIndex]) maxIndex = i;
        }

        List<int> subset = new List<int>();
        int currentIndex = maxIndex;
        while (currentIndex >= 0) {
            subset.Add(nums[currentIndex]);
            currentIndex = prevIndex[currentIndex];
        }

        return subset;
        
    }
}
