public class Solution {
    public int[] Intersect(int[] nums1, int[] nums2) 
    {
        if (nums1.Length > nums2.Length)
        {
            (nums1, nums2) = (nums2, nums1);
        }

        var lookup = new Dictionary<int, int>();
        var result = new List<int>();

        foreach(int num in nums1)
        {
            lookup.TryGetValue(num, out var count);
            lookup[num] = count + 1;
        }

        foreach(int num in nums2)
        {
            if(lookup.TryGetValue(num, out var count) && count > 0)
            {
                lookup[num] = count - 1;
                result.Add(num);
            }
        }

        return result.ToArray();

        /*
            //Alternative — Sorting + Two Pointers
            
            Array.Sort(nums1);
            Array.Sort(nums2);

            var result = new List<int>();

            int i = 0;
            int j = 0;

            while (i < nums1.Length && j < nums2.Length)
            {
                if (nums1[i] == nums2[j])
                {
                    result.Add(nums1[i]);
                    i++;
                    j++;
                }
                else if (nums1[i] < nums2[j])
                {
                    i++;
                }
                else
                {
                    j++;
                }
            }

            return result.ToArray();
        */
    }
}