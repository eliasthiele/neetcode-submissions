public class Solution {
    public int Search(int[] nums, int target) {
        int left = 0;
        int right = nums.Length-1;
        int mid = (left+right)/2;
        while (left <= right) {
            if (nums[mid] == target)
                return mid;
            else if (target > nums[mid])
                left = mid+1;
            else
                right = mid-1;
            mid = (left+right)/2;
        }
        return -1;
    }
}
