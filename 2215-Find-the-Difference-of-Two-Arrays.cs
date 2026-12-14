public class Solution {
    public IList<IList<int>> FindDifference(int[] nums1, int[] nums2) 
    {
        //Optimal solution
        var set1 = new HashSet<int>(nums1);
        var set2 = new HashSet<int>(nums2);

        set1.ExceptWith(nums2);
        set2.ExceptWith(nums1);

        return new List<IList<int>>
        {
            new List<int>(set1),
            new List<int>(set2)
        };

        // My Solution
        /*
            var lookup1 = new HashSet<int>(nums1);
            var lookup2 = new HashSet<int>(nums2);

            var list1 = new List<int>();
            var list2 = new List<int>();

            //var mainList = new List<IList<int>>();

            foreach(int num in nums1)
            {
                if(lookup2.Add(num))
                {
                    list1.Add(num);
                }
            }

            foreach(int num in nums2)
            {
                if(lookup1.Add(num))
                {
                    list2.Add(num);
                }
            }

            return new List<IList<int>>
            {
                list1, list2
            };
        */


        // LINQ Solution
        /*
            return new List<IList<int>>
            {
                nums1.Except(nums2).ToList(),
                nums2.Except(nums1).ToList()
            };
        */
    }
}