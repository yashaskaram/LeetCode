public class Solution {
    public int LengthOfLongestSubstring(string s) 
    {
        int left = 0;
        var seen = new HashSet<char>();
        int maxLength = 0;

        for(int right = 0; right < s.Length; right++)
        {
            while(seen.Contains(s[right]))
            {
                //remove all chars before new duplicate
                //s = "pwwkew", remove both p and w from hashset when dup w is found
                seen.Remove(s[left]);
                left++;
            }

            seen.Add(s[right]);
            maxLength = Math.Max(maxLength, right - left + 1);

        }
        /*
            // Dictionary solution
            // Instead of removing characters one at a time, store their last-seen      
            // indices and jump left directly past a duplicate.
            var lastSeen = new Dictionary<char, int>();
            int left = 0;
            int maxLength = 0;

            for (int right = 0; right < s.Length; right++)
            {
                if (lastSeen.TryGetValue(s[right], out int index))
                {
                    left = Math.Max(left, index + 1);
                }

                lastSeen[s[right]] = right;
                maxLength = Math.Max(maxLength, right - left + 1);
            }
        */

        return maxLength;
    }
}