public class NumArray 
{
    private readonly int[] _prefixSum;

    public NumArray(int[] nums) 
    {
        _prefixSum = new int[nums.Length+1];
        for(int i = 0; i < nums.Length; i++)
        {
            _prefixSum[i + 1] = _prefixSum[i] + nums[i];
        }
    }
    
    public int SumRange(int left, int right) 
    {
        return _prefixSum[right + 1] - _prefixSum[left];
    }
}

/**
 * Your NumArray object will be instantiated and called as such:
 * NumArray obj = new NumArray(nums);
 * int param_1 = obj.SumRange(left,right);
 */

// nums = [-2,0,3,-5,2,-1]
// prefixSum = [0, -2, -2, 1, -4, -2, -3]
// range of nums [left, right] = prefixSum[right + 1] - prefixSum[left]
// range [0, 2] = prefixSum[3] - prefixSum[0] = 1 - 0 = 1
// range [2, 5] = prefixSum[6] - prefixSum[2] = -3 - (-2) = -1
// range [0, 5] = prefixSum[6] - prefixSum[0] = -3 - (0) = -3