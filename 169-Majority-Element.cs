public class Solution {
    public int MajorityElement(int[] nums) 
    {
        /*
            // Frequency counting with early termination
            var lookup = new Dictionary<int, int>();
            int threshold = nums.Length / 2; // given

            foreach(var num in nums)
            {
                lookup.TryGetValue(num, out var count);
                count++;
                lookup[num] = count;

                if(count > threshold)
                {
                    return num; // terminate early
                }
            }
        */

        // Boyer-Moore Majority Vote Algorithm
        int candidate = 0;
        int count = 0;

        foreach(var num in nums)
        {
            if(count == 0)
            {
                candidate = num; // vote count becomes zero, select new candidate
            }

            if(num == candidate)
            {
                count++; // number matches current candidate, increase its vote count
            }
            else
            {
                count--;
            }
        }

        return candidate;
    }
}