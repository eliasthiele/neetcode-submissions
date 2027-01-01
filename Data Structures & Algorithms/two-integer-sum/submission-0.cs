public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var seen = new Dictionary<int, int>();
        int complement = 0;
        for (int i = 0; i < nums.Length; i++)
        {
            complement = target-nums[i];
            if (seen.ContainsKey(complement))
            {
                int[] indices = {seen[complement], i};
                return indices;
            }
            else
            {
                seen[nums[i]] = i;
            }
        }
        return [];
    }
}
