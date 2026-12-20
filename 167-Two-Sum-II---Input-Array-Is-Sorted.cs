public class Solution {
    public int[] TwoSum(int[] numbers, int target) 
    {
        int start = 0;
        int end = numbers.Length - 1;

        while(start < end)
        {
            int sum = numbers[start] + numbers[end];

            if (sum > target)
            {
                end--;
            }
            else if (sum < target)
            {
                start++;
            }
            else
            {
                return new[] {start + 1, end + 1};
            }
        }

        return Array.Empty<int>();
    }
}