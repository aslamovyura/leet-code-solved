using System.Text;

public class IntegerToRoman
{
    public static string Run(int num) 
    {   
        int[] values =
        {
            1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1
        };


        string[] roman =
        {
            "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I"
        };

        var sb = new StringBuilder();
        for (int i=0; i< values.Length; i++)
        {
            var value = values[i];
            while (num >= value)
            {
                num -= value;
                sb.Append(roman[i]);
            }
        }

        return sb.ToString();
    }
}