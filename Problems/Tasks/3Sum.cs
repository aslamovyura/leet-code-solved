public class ThreeSum {
    public static IList<IList<int>> Run(int[] nums) {
        
        // Array.Sort(nums);

        // List<IList<int>> tuples = [];
        // for(int i = 0; i<nums.Length; i++)
        // {
        //     for(int j=nums.Length-1; j>i; j--)
        //     {
        //         for(int k = i+1; k<j; k++)
        //         {
        //             if(nums[i]+nums[j] + nums[k] == 0)
        //             {
        //                 var tuple = new List<int> {nums[i], nums[k], nums[j]};
        //                 if (tuples.Any(t => t.SequenceEqual(tuple))) continue;
        //                 tuples.Add(tuple);      
        //             }
        //         }
        //     }
        // }

        // return tuples;


        Array.Sort(nums);

        List<IList<int>> tuples = [];
        for(int i = 0; i<nums.Length; i++)
        {
            if (i > 0 && nums[i-1]==nums[i]) continue;
            
            int j = i + 1;
            int k = nums.Length - 1;
            while (j < k)
            {
                int sum = nums[i] + nums[j] + nums[k];
                if (sum == 0)
                {
                    tuples.Add([nums[i], nums[j], nums[k]]);
                    j++;
                    k--;
                    while (j < k && nums[j] == nums[j-1]) j++;
                    while (j < k && nums[k] == nums[k+1]) k--;
                }
                else if (sum < 0)
                {
                    j++;
                }
                else
                {
                    k--;
                }
            }
        }

        return tuples;
    }
}