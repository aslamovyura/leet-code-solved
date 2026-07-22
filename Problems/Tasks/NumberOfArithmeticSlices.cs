namespace Problems;

public class NumberOfArithmeticSlices
{
    public static int Run(int[] nums) {

        long ans = 0;
        var cnt = new Dictionary<int, int>[nums.Length];

        for (int i = 0; i < nums.Length; i++) {

            cnt[i] = new Dictionary<int, int>(i);
            for (int j = 0; j < i; j++) {

                long delta = (long)nums[i] - (long)nums[j];
                if (delta < int.MinValue || delta > int.MaxValue) {
                    continue;
                }
                int diff = (int)delta;
                int sum = cnt[j].GetValueOrDefault(diff, 0);
                int origin = cnt[i].GetValueOrDefault(diff, 0);
                cnt[i][diff] = origin + sum + 1;
                ans += sum;
            }
        }
        return (int)ans;
    }
}
