public class Solution {
    public int SubarraySum(int[] nums, int k) 
    {
        int prefixSum = 0;
        int result = 0;
        var lookup = new Dictionary<int, int>();
        lookup[0] = 1;

        foreach(int num in nums)
        {
            prefixSum += num;

            if(lookup.TryGetValue(prefixSum - k, out int frequency))
            {
                result += frequency;
            }

            lookup.TryGetValue(prefixSum, out int count);
            lookup[prefixSum] = count + 1;
        }
        return result;
    }
}