public class Solution {
    public bool ContainsDuplicate(int[] nums) {
        /*
            //Solution using Dictionary
            var dict = new Dictionary<int, bool>();

            foreach(var n in nums)
            {
                if(!dict.TryAdd(n, true))
                {
                    return true;
                }
            }
            return false;
        */

        //Solution using HashSet
        var seen = new HashSet<int>();

        foreach(var n in nums)
        {
            if(!seen.Add(n))
            {
                return true;
            }
        }
        return false;
    }
}