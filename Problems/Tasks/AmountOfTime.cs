using System.ComponentModel;

namespace Problems;

public class AmountOfTime
{
    // public static int Run(TreeNode root, int start) {

    //     var graph = CreateGraphFrom(root).ToDictionary();

    //     if (!graph.ContainsKey(start)) throw new ArgumentException($"There is no such element ({start}) in the tree!");

    //     int minutes = -1;
    //     var nextNodes = new HashSet<int> {start};
    //     while(graph.Count != 0)
    //     {
    //         var newNextNodes = new HashSet<int>();
    //         foreach (var nextNode in nextNodes){
    //             if (!graph.TryGetValue(nextNode, out var values)) continue;

    //             graph.Remove(nextNode);
    //             foreach (var value in values){
    //                 newNextNodes.Add(value);
    //             }               
    //         }

    //         nextNodes = newNextNodes;
    //         minutes ++;
    //     }

    //     return minutes;
    // }

    // private static IList<KeyValuePair<int, IList<int>>> CreateGraphFrom(TreeNode root, int parent = 0){
        
    //     if (root == null) return [];
        
    //     List<KeyValuePair<int, IList<int>>> dict =[];
    //     List<int> values = [];
    //     if (parent > 0) {
    //         values.Add(parent);
    //     }

    //     if (root.left != null){
    //         values.Add(root.left.val);
    //         dict.AddRange(CreateGraphFrom(root.left, root.val));
    //     }

    //     if (root.right != null){
    //         values.Add(root.right.val);
    //         dict.AddRange(CreateGraphFrom(root.right, root.val));
    //     }

    //     dict.Add(new (root.val, values));

    //     return dict;
    // }






public static int Run(TreeNode root, int start) {
        if (root == null) return 0;
        
        Dictionary<TreeNode, TreeNode> parentMap = new Dictionary<TreeNode, TreeNode>();
        Queue<TreeNode> queue = new Queue<TreeNode>();
        HashSet<TreeNode> visited = new HashSet<TreeNode>();
        
        PopulateParentMap(root, null, parentMap, start, queue, visited);
        
        int minutes = -1; // start at -1 to count the initial node as minute 0
        
        while (queue.Count > 0) {
            int size = queue.Count;
            while (size-- > 0) {
                TreeNode current = queue.Dequeue();
                visited.Add(current);
                
                if (current.left != null && !visited.Contains(current.left)) {
                    queue.Enqueue(current.left);
                    visited.Add(current.left);
                }
                
                if (current.right != null && !visited.Contains(current.right)) {
                    queue.Enqueue(current.right);
                    visited.Add(current.right);
                }
                
                TreeNode parentOfCurrent = parentMap[current];
                if (parentOfCurrent != null && !visited.Contains(parentOfCurrent)) {
                    queue.Enqueue(parentOfCurrent);
                    visited.Add(parentOfCurrent);
                }
            }
            minutes++;
        }
        return minutes;
    }

    private static void PopulateParentMap(TreeNode node, TreeNode parentNode, Dictionary<TreeNode, TreeNode> parent,
                                   int start, Queue<TreeNode> queue, HashSet<TreeNode> visited) {
        if (node == null) return;
        
        if (node.val == start) {
            queue.Enqueue(node);
            visited.Add(node);
        }
        
        parent.Add(node, parentNode);
        PopulateParentMap(node.left, node, parent, start, queue, visited);
        PopulateParentMap(node.right, node, parent, start, queue, visited);
    }


}
