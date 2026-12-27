public class Solution {
    public double FindMaxAverage(int[] nums, int k) 
    {
        int left = 0;
        int maxSum = int.MinValue; // current sum may be less than 0, need this when compare
        int currentSum = 0;

        for(int right = 0; right < nums.Length; right++)
        {
            currentSum += nums[right];

            if((right - left + 1) == k)
            {
                maxSum = Math.Max(maxSum, currentSum);
                currentSum -= nums[left]; // outgoing number

                left++;
            }
        }

        return (double)maxSum / k;
    }
}