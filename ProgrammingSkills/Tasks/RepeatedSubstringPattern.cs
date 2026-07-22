using System.Security.Cryptography.X509Certificates;

namespace ProgrammingSkills;

public class RepeatedSubstringPattern
{
    public static bool Run(string s) {
        for (var i = 1; i < s.Length / 2 + 1; i++){
            if (s.Split(s[0..i], StringSplitOptions.RemoveEmptyEntries).Length == 0) return true;
        }

        return false;
    }
}
