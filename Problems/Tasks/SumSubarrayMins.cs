namespace Problems;

public class SumSubarrayMins
{
    private static readonly int mod = 1_000_000_007;

    public static int Run(int[] arr) {
        var l = arr.Length;

        if (l == 1)
        {
            return arr[0];
        }

        var sum = 0L;
        var s = new Stack<int>();

        for(int i = 0; i <= l; i++)
        {
            while (s.Count > 0 && arr[s.Peek()] > (i == l ? Int32.MinValue : arr[i])) 
            {
                var mid = s.Pop();
                var left = s.Count == 0 ? -1 : s.Peek();
                var right = i;

                sum += (long)arr[mid] * (mid - left) * (right - mid);
            }

            s.Push(i);
        }
        
        return (int)(sum % mod);
    }
}
