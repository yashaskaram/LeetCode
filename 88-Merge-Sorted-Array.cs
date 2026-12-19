public class Solution {
    public void Merge(int[] nums1, int m, int[] nums2, int n) 
    {
        int p1 = m - 1;
        int p2 = n - 1;
        int write = m + n - 1;

        //[1, 2, 3, 4, 0, 0]       [2, 5] p1 = 3, p2 = 1, w = 5
        //[1, 2, 3, 4, 0, 5]       [2, _] p1 = 3, p2 = 0, w = 4
        //[1, 2, 3, 4, 4, 5]       [2, _] p1 = 2, p2 = 0, w = 3
        //[1, 2, 3, 3, 4, 5]       [2, _] p1 = 1, p2 = 0, w = 2
        //[1, 2, 2, 3, 4, 5]       [2, _] p1 = 0, p2 = -1, w = 1

        while(p2 >= 0)
        {
           if (p1 >= 0 && nums1[p1] > nums2[p2])
           { //keep shifting element within in nums1 to right until nums1's element is greater than nums2
                nums1[write] = nums1[p1];
                p1--;
            }
            else
            { // when modifying nums1 from nums2's element
                nums1[write] = nums2[p2];
                p2--;
            }
            write--;
        }   
    }
}