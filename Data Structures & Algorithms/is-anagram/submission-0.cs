using System.Linq;
public class Solution {
    public bool IsAnagram(string s, string t) {
        int[] Count(string word)
        {
            var counts = new int[26];
            foreach (char c in word) counts[c - 'a']++;
            return counts;
        }
        var scounts = Count(s);
        var tcounts = Count(t);
        return scounts.SequenceEqual(tcounts);
    }
}
