public class Solution {
    public int[] RunningSum(int[] n) {
        for (int i = 1; i < n.Length; i ++)
        {
            n[i] = n[i-1]+n[i];
        }
        return n;
    }
}
