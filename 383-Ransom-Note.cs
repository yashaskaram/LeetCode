public class Solution 
{
    // ransomNote (string1) = "aa", magazine (string2) = "aab"
    /* Verify if string1 is a subset of string2 i.e if all the letters of string1 are present in string2. If yes then return true else return false */
    public bool CanConstruct(string ransomNote, string magazine) 
    {
        if(ransomNote.Length > magazine.Length)
        {
            return false;
        }

        int[] counts = new int[26];

        foreach(char c in magazine)
        {
            counts[c - 'a']++;
        }

        //Alternative Approaches
        /*
            pre-decrement solution
            foreach(char c in ransomNote)
            {
                if(--counts[c - 'a'] < 0)
                {
                    return false;
                }
            }

            //LINQ solution
             var available = magazine
                .GroupBy(c => c)
                .ToDictionary(g => g.Key, g => g.Count());

            return ransomNote
                .GroupBy(c => c)
                .All(g => available.TryGetValue(g.Key, out var count)
                        && count >= g.Count());
        */

        foreach(char c in ransomNote)
        {
            counts[c  - 'a']--;
        }

        foreach(int count in counts)
        {
            if(count < 0)
            {
                return false;
            }
        }

        return true;
    }
}