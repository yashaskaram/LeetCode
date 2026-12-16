public class Solution {
    public bool IsPalindrome(string s) 
    {
        /*
             var string = new String(
                s.Where(char.IsLetterOrDigit)
                .Select(char.ToLowerInvariant)
                .ToArray()
            )
        */

        int left = 0; 
        int right = s.Length - 1;

        while(left < right)
        {
            if(!char.IsLetterOrDigit(s[left]))
            {
                left++;
                continue;
            }
            
            if(!char.IsLetterOrDigit(s[right]))
            {
                right--;
                continue;
            }

            if(char.ToLowerInvariant(s[left]) != 
                char.ToLowerInvariant(s[right]))
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }
}