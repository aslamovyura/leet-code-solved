namespace ProgrammingSkills;

public class PlusOne
{
    public static int[] Run(int[] digits) {
        
        var increaseNext = false;
        for (int i = digits.Length - 1; i >= 0; i--)
        {
            if (digits[i] == 9) {
                digits[i] = 0;
                increaseNext = true;
            }
            else {
                digits[i]++;
                increaseNext = false;
                break;
            }
        }

        if (increaseNext){
            digits = digits.Prepend(1).ToArray();
        }

        return digits;
    }
}
