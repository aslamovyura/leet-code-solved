using System.ComponentModel.Design;

namespace Problems;

public class LeafSimilar
{
    public static bool Run(TreeNode root1, TreeNode root2) {

        var a1 = Serialize(root1);
        var a2 = Serialize(root2);

        return a1.SequenceEqual(a2);
        // return Serialize(root1).SequenceEqual(Serialize(root2));
    }

    private static IList<int> Serialize(TreeNode root){

        if (root == null) return [];
        if (root.left == null && root.right == null) return [root.val];
        
        var vals = new List<int>();
        vals.AddRange(Serialize(root.left));
        vals.AddRange(Serialize(root.right));

        return vals.ToArray();
    }
}
