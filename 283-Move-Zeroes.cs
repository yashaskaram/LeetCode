public class Solution {
    public void MoveZeroes(int[] nums) 
    {
        int write = 0;

        for(int read = 0; read < nums.Length; read++)
        {
            if(nums[read] != 0)
            {
                if(read != write)
                {
                    (nums[write], nums[read]) = 
                        (nums[read], nums[write]);
                }

                write++;
            }
        }
        /*
            // My Solution
            int left = 0;
            int right = 1;

            while(right < nums.Length)
            {
                if(nums[left] == 0 && nums[right] != 0)
                {
                    nums[left] = nums[right];
                    nums[right] = 0;
                    left++;
                    right++;
                }
                else if (nums[left] == 0 && nums[right] == 0)
                {
                    right++;
                }
                else
                {
                    left++;
                    right++;
                }
            }
        */
    }
}