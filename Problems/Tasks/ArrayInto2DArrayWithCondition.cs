using System.Collections.Generic;

namespace Problems;

public class ArrayInto2DArrayWithCondition
{
    public static IList<IList<int>> Run(int[] nums) {
        
        var groups = nums.GroupBy(x => x).Select(g => (g.Key, g.Count()));  
        var rowsCount = groups.Max(g => g.Item2);

        var rows = new List<IList<int>>();
        for (var j = 0; j < groups.Max(g => g.Item2); j++)
        {
            rows.Add(new List<int>());
        }
        

        foreach (var group in groups)
        {
            for (var i = 0; i < group.Item2; i++)
            {
                rows[i].Add(group.Key);
            }
        }

        return rows;
    }
}
