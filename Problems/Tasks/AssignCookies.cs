namespace Problems;

public class AssignCookies
{
    public static int Run(int[] g, int[] s) 
    {
        Array.Sort(g);
        Array.Sort(s);

        int gi = 0;
        int si = 0;
        int contentChildren = 0;
        while (gi < g.Length && si < s.Length)
        {
            if (s[si] >= g[gi])
            {
                contentChildren++;
                gi++;
            }
            si++;

        }
        return contentChildren;
    }
}
