public class Solution {
    public void MoveZeroes(int[] nums) {
        int insertPos = 0; // Points to where the next non-zero element should go

        // Step 1: Move non-zero elements to the front
        for (int i = 0; i < nums.Length; i++) {
            if (nums[i] != 0) {
                nums[insertPos++] = nums[i];
            }
        }

        // Step 2: Fill the rest with zeroes
        while (insertPos < nums.Length) {
            nums[insertPos++] = 0;
        }
    }
}
