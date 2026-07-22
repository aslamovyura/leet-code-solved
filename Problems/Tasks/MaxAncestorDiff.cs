namespace Problems;

public class MaxAncestorDiff
{
    public static int Run(TreeNode root) {
        
        return FindMaxDiff(root, root.val, root.val);
    }

    private static int FindMaxDiff(TreeNode root, int minAncestorVal, int maxAncestorVal){

        if (root == null) return 0;

        var diff1 = Math.Abs(root.val - minAncestorVal);
        var diff2 = Math.Abs(maxAncestorVal - root.val);
        var maxDiff = Math.Max(diff1, diff2);

        minAncestorVal = Math.Min(root.val, minAncestorVal);
        maxAncestorVal = Math.Max(root.val, maxAncestorVal);

        var maxLeftDiff = FindMaxDiff(root.left, minAncestorVal, maxAncestorVal);
        var maxRightDiff = FindMaxDiff(root.right, minAncestorVal, maxAncestorVal);
        
        maxDiff = Math.Max(Math.Max(maxDiff, maxLeftDiff), maxRightDiff);

        return maxDiff;
    }
}
