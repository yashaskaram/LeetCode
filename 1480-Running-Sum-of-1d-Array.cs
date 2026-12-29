public class Solution {
    public int[] RunningSum(int[] nums) 
    {
        /*
            int[] result = new int[nums.Length];
            int sum = 0;

            for(int i = 0; i < nums.Length; i++)
            {
                sum += nums[i];
                result[i] = sum;
            }

            return result;
        */

        for(int i = 1; i < nums.Length; i++)
        {
            nums[i] += nums[i-1];
        }

        return nums;
    }
}