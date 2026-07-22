using Problems;

public static class SummetricTree
{

    public static bool IsSymmetric(TreeNode root) {
        
        return IsSymmetric(root.left, root.right);
    }


    public static bool IsSymmetric(TreeNode p, TreeNode q) {
    
        if (p == null && q == null) return true;
        if (p == null ^ q == null) return false;
        if (p.val != q.val) return false;

        if (p.left == null ^ q.right == null) return false;
        if (p.right == null ^ q.left == null) return false;

        if (p.left != null && q.right != null)
        {
            if (!IsSymmetric(p.left, q.right)) return false;
        }
        
        if (p.right != null && q.left != null)
        {
            if (!IsSymmetric(p.right, q.left)) return false;
        }

        return true;
    }


    // public static bool IsSymmetric(TreeNode root)
    // {
    //     if (root.left?.val != root.right?.val) return false;

    //     var leftNumbers = SelializeLeft(root.left);
    //     var rightNumbers = SelializeRight(root.right);

    //     using var leftEnum = leftNumbers.GetEnumerator();
    //     using var rightEnum = rightNumbers.GetEnumerator();

    //     bool leftHasMore = true;
    //     bool rightHasMore = true;
    //     while(leftHasMore || rightHasMore)
    //     {
    //         if (leftHasMore ^ rightHasMore) return false;
            
    //         leftHasMore = leftEnum.MoveNext();
    //         rightHasMore = rightEnum.MoveNext();

    //         if (leftEnum.Current != rightEnum.Current) return false;
    //     }

    //     return true;
    // }

    // public static IEnumerable<int?> SelializeLeft(TreeNode? node)
    // {
    //     if (node == null) yield break;

    //     yield return node.left?.val;
    //     yield return node.right?.val;
    //     foreach (var val in SelializeLeft(node.left))
    //     {
    //         yield return val;
    //     }

    //     foreach (var val in SelializeLeft(node.right))
    //     {
    //         yield return val;
    //     }
    // }

    // public static IEnumerable<int?> SelializeRight(TreeNode? node)
    // {
    //     if (node == null) yield break;

    //     yield return node.right?.val;
    //     yield return node.left?.val;
        
    //     foreach (var val in SelializeRight(node.right))
    //     {
    //         yield return val;
    //     }
    //     foreach (var val in SelializeRight(node.left))
    //     {
    //         yield return val;
    //     }
    // }
}


