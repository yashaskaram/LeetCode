public class Solution {
    public IList<IList<int>> GroupThePeople(int[] groupSizes) 
    {
        /*
            Problem says that we have groupSizes = [2,3,1,3,3,2]

                groupSizes = [2 , 3 , 1 , 3 , 3 , 2]
                people = [0 , 1 , 2 , 3 , 4 , 5] (indices)

                groupSize 1 : [2] (indices)
                groupSize 2 : [0, 5] (indices)
                groupSize 3 : [1, 3, 4] (indices)
        */
        var result = new List<IList<int>>();
        var groups = new Dictionary<int, IList<int>>();

        for(int i = 0; i < groupSizes.Length; i++)
        {
            int size = groupSizes[i];

            // Single lookup: get existing list or create and store a new one
            if(!groups.TryGetValue(size, out var people))
            {
                people = new List<int>();
                groups[size] = people;
            }

            people.Add(i);
            
            // Once the list reaches capacity, move it to result and remove the key
            if(people.Count == size)
            {
                result.Add(people);
                groups.Remove(size);
            }
        }

        return result;
    }
}