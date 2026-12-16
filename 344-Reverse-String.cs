public class Solution {
    public void ReverseString(char[] s) 
    {
        // Optimal Solution
        int left = 0;
        int right = s.Length - 1;

        while(left < right)
        {
            char temp = s[left];
            s[left] = s[right];
            s[right] = temp;

            left++;
            right--; 
        }

        /*
            // LINQ Solution
            var reversed = s.Reverse().ToArray();
            Array.Copy(reversed, s, s.Length);
        */

        /*
            // C# Solution
            int left = 0;
            int right = s.Length - 1;

            while (left < right)
            {
                (s[left], s[right]) = (s[right], s[left]);

                left++;
                right--;
            }
        */
    }
}