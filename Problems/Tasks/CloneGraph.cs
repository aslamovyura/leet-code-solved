using System.Security.Cryptography.X509Certificates;

public class CloneGraph {
    public Node Run(Node node) {

        Dictionary<Node, Node> graph = [];
        return DeepClone(node, graph);
    }

    public Node DeepClone(Node node, Dictionary<Node, Node> graph)
    {
        if (node == null) return null;
        if (graph.TryGetValue(node, out var clone)) return clone;

        graph[node] = new Node(node.val);

        List<Node> neighbors = [];
        for (int i = 0; i< node.neighbors.Count; i++)
        {
            if (!graph.TryGetValue(node.neighbors[i], out var neighbor))
            {
                neighbor = DeepClone(node.neighbors[i], graph);
                graph[node.neighbors[i]] = neighbor;
            }

            neighbors.Add(neighbor);
        }

        graph[node].neighbors = neighbors;
        return graph[node];
    }
}