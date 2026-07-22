namespace ProgrammingSkills;

public class LengthOfLIS
{
    // public static int Run(int[] nums) {
        
    //     int[] lengths = Enumerable.Repeat(1, nums.Length).ToArray();
        
    //     int maxLength = 1;
    //     for (int curr=0; curr < nums.Length; curr++){
    //         for (int prev = 0; prev < curr; prev ++){
    //             if (nums[curr] <= nums[prev]) continue;

    //             lengths[curr] = Math.Max(lengths[curr], 1+lengths[prev]);
    //             maxLength = Math.Max(maxLength, lengths[curr]);
    //         }
    //     }
    //     return maxLength;
    // }

// Strange...
        // int c = 0;
		// for (int i = 1; i < nums.Length; i++)
		// {
		// 	if (nums[i] > nums[c])
		// 	{
		// 		nums[++c] = nums[i];
		// 		continue;
		// 	}

		// 	var idx = Array.BinarySearch(nums, 0, c, nums[i]);
		// 	if (idx < 0)
		// 	{
        //         var x = ~idx;
		// 		nums[~idx] = nums[i];
		// 	}
		// }
		// return c + 1;






        // var sequencies = new List<List<int>>();
        // foreach (var num in nums)
        // {
        //     var added = false;
        //     foreach (var sequence in sequencies)
        //     {
        //         if (sequence.Last() <= num) continue;

        //         sequence.Add(num);
        //         added = true;
        //     }

        //     if (added) continue;

        //     sequencies.Add([num]);
        // }

        // return sequencies.Max(s => s.Count);


    public static int Run(int[] nums) {

        var sub = new List<int> { nums[0] };
        
        for (int i = 1; i < nums.Length; i++) {
            int num = nums[i];
            if (num > sub[^1]) {
                sub.Add(num);
            } else {
                int j = BinarySearch(sub, num);
                sub[j] = num;
            }
        }
        return sub.Count;
    }
    
    private static int BinarySearch(List<int> sub, int num) {
        int left = 0;
        int right = sub.Count - 1;
        int mid;
        
        while (left < right) {
            mid = (left + right) / 2;
            if (sub[mid] == num)
                return mid;
            if (sub[mid] < num)
                left = mid + 1;
            else
                right = mid;
        }
        return left;
    }


}
