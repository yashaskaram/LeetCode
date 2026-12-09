public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var lookup = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            int complement = target - nums[i];

            if (lookup.TryGetValue(complement, out var index))
            {
                return new int[] {index, i};
            }

            lookup[nums[i]] = i;
        }

        return Array.Empty<int>();
    }
}