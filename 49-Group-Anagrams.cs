public class Solution {
    public IList<IList<string>> GroupAnagrams(string[] strs) 
    {
        var groups = new Dictionary<string, IList<string>>();

        foreach(string str in strs)
        {
            var characters = str.ToCharArray();
            Array.Sort(characters);
            string key = new string(characters);

            if(groups.TryGetValue(key, out var group))
            {
                group.Add(str);
            }
            else
            {
                groups[key] = new List<string>{ str };
            }
        }

        return groups.Values.ToList();
    }
}