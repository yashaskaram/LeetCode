public class Solution {
    public bool CheckInclusion(string s1, string s2) 
    {
        if(s1.Length > s2.Length) return false;

        int k = s1.Length;
        int[] targetCounts = new int[26];
        int[] windowCounts = new int[26]; 

        for(int i = 0; i < k; i++)
        {
            targetCounts[s1[i] - 'a']++;
            windowCounts[s2[i] - 'a']++;
        }

        for(int i = k; i < s2.Length; i++)
        {
            if (Matches(targetCounts, windowCounts)) return true;

            // Add incoming character on the right
            windowCounts[s2[i] - 'a']++;

            // Remove outgoing character on the left
            windowCounts[s2[i - k] - 'a']--;
        }

        return Matches(targetCounts, windowCounts);
    }

    private bool Matches(int[] a, int[] b)
    {
        for(int i = 0; i < a.Length; i++)
        {
            if(a[i] != b[i]) return false;
        }

        return true;
    }
}