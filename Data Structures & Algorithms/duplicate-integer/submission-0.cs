public class Solution {
    public bool hasDuplicate(int[] nums) {
        // use a hashset
        // for each element: if it's in the ser, return false
        // otherwise add it to the set
        // return true after exiting the loop
        var set = new HashSet<int>();
        foreach (int n in nums) 
        {
            if (set.Contains(n))
            {
                return true;
            }
            else
            {
                set.Add(n);
            }
        }
        return false;
    }
}