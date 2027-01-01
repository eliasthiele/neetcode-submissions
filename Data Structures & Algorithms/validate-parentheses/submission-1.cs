public class Solution {
    public bool IsValid(string s) {
        if (s.Length == 0)
            return true;
        var brackets = new Dictionary<char, char>
        {
            {')', '('},
            {']', '['},
            {'}', '{'}
        };
        var stack = new Stack<char>();
        char cur = '\0';
        for (int i = 0; i < s.Length; i++)
        {
            if (brackets.ContainsKey(s[i])) 
            {
                if (stack.Count == 0) 
                    return false;
                cur = stack.Pop();
                if (cur != brackets[s[i]])
                    return false;
            }      
            else
            {
                stack.Push(s[i]);
            }
        }
        return stack.Count == 0;
    }
}
