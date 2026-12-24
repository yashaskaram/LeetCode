public class Solution {
    public int MaxArea(int[] height) 
    {
        /*
            Explanation of example:

            height = [1,8,6,2,5,4,8,3,7]
            Most of us thought answer for this should have been 8x8=64.
            But its 7X7=49 because the selected points are 8,7. and the
            index of 8 = 1,
            index of 7 = 8,
            8 - 1 = 7
            distance (length) between two selected point is 7.

            And the height is min(8,7) = 7.

            hence 7(length)X7(length) = 49.
        */

        int left = 0;
        int right = height.Length - 1;
        int maxArea = 0;

        while(left < right)
        {
            int area = Math.Min(height[left], height[right]) * (right - left);
            maxArea = Math.Max(area, maxArea);

            if(height[left] < height[right])
            {
                left++;
            }
            else
            {
                right--;
            }
            /*
            //You can simplify the maximum-area calculation using Math.Max(), as above
                if(area > maxArea)
                {
                    maxArea = area;
                }
            */
        }

        return maxArea;
        /*
            [1,4,6,2,5,4,8,3,7] // my test case
            l = 1, r = 7, area = min(1, 7) * (8-0) = 8
            --move l
            l = 4, r = 7, area = min(4, 7) * (8-1) = 28
            --move l
            l = 6, r = 7, area = min(6, 7) * (8-2) = 36
            --move l
            l = 2, r = 7, area = min(2, 7) * (8-3) = 10
            --move l
            l = 5, r = 7, area = min(5, 7) * (8-4) = 20
            --move l
            l = 4, r = 7, area = min(4, 7) * (8-5) = 12
            --move l
            l = 8, r = 7, area = min(8, 7) * (8-6) = 14
            --move r
            l = 8, r = 3, area = min(8, 3) * (7-6) = 5

            final maxArea = 36
        */

    }
}