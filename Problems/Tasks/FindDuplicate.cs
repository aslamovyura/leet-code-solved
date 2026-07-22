namespace Problems;

public class FindDuplicate
{
    public static int Run(int[] nums) {
        
        // Floyd’s Cycle Finding Algorithm.
        // Represent nums as linked list: value is the reference to another node.
        int slow = nums[0]; // Slow pointer. Makes one step at each iteration.
        int fast = nums[0]; // Fast pointer. Makes two steps at each iteration.
        do{
            slow = nums[slow];
            fast = nums[nums[fast]];
        }
        while (slow != fast);

        // Makes another loop at the same speed.
        // The positin, where they meet, is the entry of the cycle (duplicating element).
        slow = nums[0];
        while (slow != fast) {
            slow = nums[slow];
            fast = nums[fast];
        }

        return fast;
    }
}
