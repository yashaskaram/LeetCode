public class Solution {
    public bool IsIsomorphic(string s, string t) {
        
        if(s.Length != t.Length)
        {
            return false;
        }

        var mapping = new Dictionary<char, char>();
        var seen = new HashSet<char>();
        //s = "ab";
        //t = "cc";

        for(int i = 0; i < s.Length; i++)
        {
           if(!mapping.TryGetValue(s[i], out var character))
           {
                if(!seen.Add(t[i]))
                {
                    return false;
                }
                mapping[s[i]] = t[i];
           }
           else if (character != t[i])
           {
                return false;
           }
        }
        
        return true;

        /*
            if (s.Length != t.Length)
            return false;
    
            var mapping = new Dictionary<char, char>();
            var used = new HashSet<char>();
        
            for (int i = 0; i < s.Length; i++)
            {
                if (mapping.TryGetValue(s[i], out var target))
                {
                    if (target != t[i])
                        return false;
                }
                else
                {
                    if (!used.Add(t[i]))
                        return false;
        
                    mapping[s[i]] = t[i];
                }
            }
        
            return true;
        */
    }
}
