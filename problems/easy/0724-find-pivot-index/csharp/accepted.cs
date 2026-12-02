using System.Linq;

public class Solution {
    public int PivotIndex(int[] nums) {
        int sum = nums.Sum(), leftsum = 0, pivot=-1;
        for (int i = 0; i < nums.Length; i ++)
        {
            sum -= nums[i];
            if (sum == leftsum)
            {
                pivot = i;
                break;
            }
            leftsum += nums[i];
        }        
        return pivot;
        
    }
}
