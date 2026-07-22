namespace Problems;

public class JobScheduling
{
    public static int Run(int[] startTime, int[] endTime, int[] profit) {
        
        int n = startTime.Length;
        List<Job> jobs = [];
        
        for (int i = 0; i < n; i++) {
            jobs.Add(new Job(startTime[i], endTime[i], profit[i]));
        }
        
        jobs.Sort((x, y) => x.EndTime.CompareTo(y.EndTime));
        
        int[] dp = new int[n + 1];
        
        for (int i = 1; i <= n; i++) {
            dp[i] = Math.Max(dp[i - 1], jobs[i - 1].Profit);
            for (int j = i - 1; j > 0; j--) {
                if (jobs[i - 1].StartTime >= jobs[j - 1].EndTime) {
                    dp[i] = Math.Max(dp[i], dp[j] + jobs[i - 1].Profit);
                    break;
                }
            }
        }
        
        return dp[n];
    }

    private class Job(int startTime, int endTime, int profit)
    {
        public int StartTime { get; init; } = startTime;
        public int EndTime { get; init; } = endTime;
        public int Profit { get; init; } = profit;

        public override string ToString()
        {
            return $"[{this.StartTime}:{this.EndTime}] {this.Profit}";
        }
    }
}
