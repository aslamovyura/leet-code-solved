namespace ProgrammingSkills;

public class MoveZeroes
{
    public static void Run(int[] nums) {
        
        if(nums.Length==1) return;
        int j = 0;
        for(int i = 0; i<nums.Length; i++){
            if(nums[i]== 0) continue;
            nums[j++]=nums[i];     
        }

        while (j < nums.Length){
            nums[j++] = 0;
        }
    }
}
