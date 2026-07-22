using System.Runtime.CompilerServices;

namespace Problems;

public class EvalRPN
{

    public static int Run(string[] tokens) {

        int.TryParse(tokens[0], out int val);
        if (tokens.Length == 1) return val;
        
        Stack<int> stack = new();
        stack.Push(val);
        
        for (int i = 1; i < tokens.Length; i++){
            switch(tokens[i]){
                case "*":
                    stack.Push(stack.Pop() * stack.Pop());
                    break;
                
                case "/":
                    var val1 = stack.Pop();
                    var val2 = stack.Pop();
                    stack.Push(val2 / val1);
                    break;

                case "+":
                    stack.Push(stack.Pop() + stack.Pop());
                    break;

                case "-":
                    val1 = stack.Pop();
                    val2 = stack.Pop();
                    stack.Push(val2 - val1);
                    break;

                default:
                    int.TryParse(tokens[i], out val);
                    stack.Push(val);
                    break;
            }
        }
        return stack.Pop();
    }
}
