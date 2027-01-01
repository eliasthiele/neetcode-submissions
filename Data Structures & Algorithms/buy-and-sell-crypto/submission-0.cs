public class Solution {
    public int MaxProfit(int[] prices) {
        int left = 0;
        int max = 0;
        for (int right = 1; right < prices.Length; right++) 
        {
            if (prices[right] < prices[left])
                left = right;
            else
                max = Math.Max(max, prices[right] - prices[left]);
        }
        return max;
    }
}
