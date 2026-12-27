public class Solution {
    public int MaxVowels(string s, int k) 
    {
        string vowels = "aeiou";
        int left = 0;
        int currentVowels = 0;
        int maxVowels = 0;

        for(int right = 0; right < s.Length; right++)
        {
            if(vowels.Contains(s[right], StringComparison.OrdinalIgnoreCase))
            {
                currentVowels++;
            }

            if(right - left + 1 == k)
            {
                maxVowels = Math.Max(maxVowels, currentVowels);

                if(vowels.Contains(s[left], StringComparison.OrdinalIgnoreCase))
                {
                    currentVowels--;
                }

                left++;
            }
        }
        return maxVowels;
    }
}