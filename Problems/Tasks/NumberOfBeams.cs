using System.Threading.Tasks.Dataflow;

namespace Problems;

public class NumberOfBeams
{
    public static int Run(string[] bank) 
    {
        int beams = 0;
        int previousLasers = 0;
        for (var i =0; i< bank.Length; i++)
        {
            var lasers = bank[i].AsSpan().Count('1');
            if (lasers == 0) continue;

            if (previousLasers > 0)
            {
                beams += previousLasers * lasers;
            }
            previousLasers = lasers;
        }

        return beams;
    }
}
