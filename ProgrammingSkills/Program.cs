using System.Net.WebSockets;
using ProgrammingSkills;


// var s = "abab";
// var s = "abcac";

// int[] nums = [3,5,1];
int[] nums = [1,2,4];
// var nums = new int[] {0};

var res = CanMakeArithmeticProgression.Run(nums);
System.Console.WriteLine($"Result: {res}");