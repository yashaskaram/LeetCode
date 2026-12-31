public class Solution {
    public int FindMaxLength(int[] nums) 
    {
        // [-1, 1, -1]
        var firstSeen = new Dictionary<int, int>();
        firstSeen[0] = -1;
        // {0: -1, -1: 0}
        int prefixSum = 0;
        int maxLength = 0;

        for(int i = 0; i < nums.Length; i++)
        {
            prefixSum += nums[i] == 0 ? -1 : 1;;

            if(!firstSeen.TryGetValue(prefixSum, out int index))
            {
                firstSeen[prefixSum] = i;
            }
            else
            {

                maxLength = Math.Max(maxLength, i - index);
            }
        }
        return maxLength;
    }
}