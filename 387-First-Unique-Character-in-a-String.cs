public class Solution {
    public int FirstUniqChar(string s) 
    {
        int[] counts = new int[26];

        foreach (char c in s)
        {
            counts[c - 'a']++;
        }

        for (int j = 0; j < s.Length; j++)
        {
            if(counts[s[j] - 'a'] == 1)
            {
                return j;
            }
        }

        return -1;
    }
}