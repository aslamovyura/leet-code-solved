namespace Problems;

public class PseudoPalindromicPaths
{
    public static int Run (TreeNode root) {
        
        if (root.left == null && root.right == null) return 1;

        int count = CountPseudoPalindromPaths(root, 0);
        return count;
    }

    private static int CountPseudoPalindromPaths(TreeNode root, int pathMask){

        if (root == null) return 0;

        int valMask = 1 << root.val - 1;
        pathMask ^= valMask;

        if (root.left == null && root.right == null){
            return IsPseudoPalindrom(pathMask) ? 1 : 0;
        }

        int count = 0;
        count += CountPseudoPalindromPaths(root.left, pathMask);
        count += CountPseudoPalindromPaths(root.right, pathMask);

        return count;
    }

    private static bool IsPseudoPalindrom(int mask) {
        int count = 0;
        while (mask > 0) {
            count += mask & 1;
            mask >>= 1;
        }
        return count <= 1;
    }
}
