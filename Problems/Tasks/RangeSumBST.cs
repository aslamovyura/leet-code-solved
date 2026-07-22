namespace Problems;

public class RangeSumBST
{
    public static int Run(TreeNode root, int low, int high) {
        
        int sum = 0;

        if (root.val >= low && root.val <= high) 
            sum += root.val;

        if (root.left != null){
            sum += Run(root.left, low, high);
        }

        if (root.right != null){
            sum += Run(root.right, low, high);
        }

        return sum;






        // if (root==null) return 0;

        // int sum = 0;

        // if (root.val >= low && root.val <= high) 
        //     sum += root.val;

        // if (root.val>low)
        //     sum += Run(root.left, low, high);

        // if (root.val<high)
        //     sum += Run(root.right, low, high);

        // return sum;

    }

    
} 