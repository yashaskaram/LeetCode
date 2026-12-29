public class Solution {
    public int PivotIndex(int[] nums) 
    {

        int leftSum = 0; //prefix sum
        int totalSum = 0;

        foreach(int num in nums)
        {
            totalSum += num;
        }

        //OR
        
        //int totalSum = nums.Sum(); //LINQ
        
        for(int i = 0; i < nums.Length; i++)
        {
            int rightSum = totalSum - leftSum - nums[i];

            if(rightSum == leftSum)
            {
                return i;
            }

            leftSum += nums[i];

        }

        return -1;
    }
}