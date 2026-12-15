public class Solution {
    public bool WordPattern(string pattern, string s) 
    {
        var mapping = new Dictionary<char, string>();
        var used = new HashSet<string>();

        string[] words = s.Split(" ");

        if (pattern.Length != words.Length)
        {
            return false;
        }

        for(int i = 0; i < pattern.Length; i++)
        {
            if(mapping.TryGetValue(pattern[i], out var target))
            {
                if(target != words[i])
                {
                    return false;
                }
            }
            else
            {
                if(!used.Add(words[i]))
                {
                    return false;
                }
                mapping[pattern[i]] = words[i];
            }
        }

        return true;
    }
}