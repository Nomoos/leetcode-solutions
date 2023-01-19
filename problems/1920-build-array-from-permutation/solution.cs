public class Solution {
    public int[] BuildArray(int[] nums) {
        int[] A = new int[nums.Length];
        for(int i = 0; i < nums.Length; i++)
            A[i] = nums[nums[i]];     
        return A;
    }
}
