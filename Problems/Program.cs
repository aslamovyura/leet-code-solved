
// // int[] nums = [-1,0,1,2,-1,-4];
// int[] nums = [-100,-70,-60,110,120,130,160];
// var result = ThreeSum.Run(nums);

// Console.WriteLine(result);



Node node1 = new Node(1);
Node node2 = new Node(2);
Node node3 = new Node(3);
Node node4 = new Node(4);

node1.neighbors = new List<Node> {node2, node4};
node2.neighbors = new List<Node> {node1, node3};
node3.neighbors = new List<Node> {node2, node4};
node4.neighbors = new List<Node> {node1, node3};


var cloneGraph = new CloneGraph();
var cloneNode1 = cloneGraph.Run(node1);

Console.WriteLine(cloneNode1);