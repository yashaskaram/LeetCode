public class Solution {
    public int[] Intersection(int[] nums1, int[] nums2) {

        var lookup = new HashSet<int>(nums1);
        var result = new List<int>();

        foreach(var n in nums2)
        {
            if(lookup.Remove(n))
            {
                result.Add(n);
            }
        }
        return result.ToArray();
    }
}