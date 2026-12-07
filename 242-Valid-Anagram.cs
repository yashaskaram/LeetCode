public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length)
        {
            return false;
        }
        /*
            // 1. Single Dictionary solution (non-Linq)
            var dict = new Dictionary<char, int>();

            foreach(var c in s)
            {
                dict.TryGetValue(c, out var count);
                dict[c] = count + 1;
            }

            foreach(var c in t)
            {
                if(!dict.TryGetValue(c, out var count) || count == 0)
                {
                    return false;
                }

                dict[c] = count-1;
            }

            return true;
        */

        // Frequency Array (see notes)
        int[] counts = new int[26];

        for(int i = 0; i < s.Length; i++)
        {
            counts[s[i] - 'a']++;
            counts[t[i] - 'a']--;
        }

        foreach(var count in counts)
        {
            if (count != 0)
            {
                return false;
            }
        }

        return true;
    }
}