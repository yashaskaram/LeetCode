public class Solution {
    public string[] UncommonFromSentences(string s1, string s2) 
    {
        /*
            // LINQ alternative
            return (s1 + " " + s2)
                        .Split(' ')
                        .GroupBy(word => word)
                        .Where(g => g.Count() == 1)
                        .Select(g => g.Key)
                        .ToArray();
        */
        var lookup = new Dictionary<string, int>();
        var uncommon = new List<string>();

        foreach(string word in (s1 + " " + s2).Split(' '))
        {
            lookup.TryGetValue(word, out int count);
            lookup[word] = count + 1;
        }

        foreach(var kvp in lookup)
        {
            if(kvp.Value == 1)
            {
                uncommon.Add(kvp.Key);
            }
        }

        return uncommon.ToArray();
    }
}