namespace Problems;

public class MaxLength
{
    public static int Run(IList<string> arr) {

        List<int> uniqueMasks = [0];
        int maxLength = 0;

        foreach (string word in arr) {

            if (!TryConvertToUniqueBitMask(word, out int mask)) continue;

            List<int> newCombinedMasks = [];
            foreach (int existingMask in uniqueMasks) {
                if ((existingMask & mask) > 0) continue;

                int combinedMask = existingMask | mask;
                newCombinedMasks.Add(combinedMask);
                maxLength = Math.Max(maxLength, GetNonZeroBitCount(combinedMask));
            }
            uniqueMasks.AddRange(newCombinedMasks);
        }

        return maxLength;
    }

    private static bool TryConvertToUniqueBitMask(string word, out int wordMask){
        wordMask = 0;
        bool isUnique = true;

        foreach (char c in word) {
            int charMask = 1 << (c - 'a');
            if ((wordMask & charMask) > 0) {
                isUnique = false;
                break;
            }
            wordMask |= charMask;
        }

        return isUnique;
    }

    private static int GetNonZeroBitCount(int n) {
        int count = 0;
        while (n > 0) {
            count += n & 1;
            n >>= 1;
        }
        return count;
    }
}
