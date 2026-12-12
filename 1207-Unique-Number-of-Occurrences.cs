public class Solution {
    public bool UniqueOccurrences(int[] arr) {
        var counts = new Dictionary<int, int>();
        var seen = new HashSet<int>();

        foreach(int n in arr)
        {
            counts.TryGetValue(n, out var count);
            counts[n] = count + 1;
        }

        foreach(int frequency in counts.Values)
        {
            if(!seen.Add(frequency))
            {
                return false;
            }
        }

        /*
            //LINQ solution
            var counts = arr
                .GroupBy(n => n)
                .Select(g => g.Count())
                .ToList();
            //check if list is consist of distict solutions
            return counts.Count == counts.Distinct().Count();
        */

        return true;
    }
}