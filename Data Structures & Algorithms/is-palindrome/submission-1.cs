public class Solution {
    public bool IsPalindrome(string s) {
        int left = 0;
        int right = s.Length-1;
        while (left < right)
        {
            while (left < s.Length && !char.IsLetterOrDigit(s[left]))
                left++;
            while (right >= 0 && !char.IsLetterOrDigit(s[right]))
                right--;
            if (left < s.Length && right >= 0 && char.ToLower(s[left]) != char.ToLower(s[right]))
                return false;
            left++;
            right--;
        }
        return true;
    }
}
