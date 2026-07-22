using System.Net.Sockets;

namespace Problems;

public class MinOperations
{
    public static int Run(int[] nums)
    {
        var dict = new Dictionary<int, int>();
        foreach(var num in nums)
        {
            if (dict.TryGetValue(num, out _))
            {
                dict[num]++;
                continue;
            }

            dict[num] = 1;
        }

        var operations = 0;
        foreach (var value in dict.Values)
        {
            if (value == 1) return -1;

            operations += value / 3;
            if ((value % 3) > 0)
            {
                operations ++;
            }
        }

        return operations;
    }
}
