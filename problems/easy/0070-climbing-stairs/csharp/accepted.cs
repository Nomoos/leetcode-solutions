public class Solution {
    public int ClimbStairs(int n) {
        if(n == 1)
        {
            return 1;
        
        }
        int[] options = new int [n + 1];
        options[1] = 1;
        options[2] = 2; 
        for (int i = 3; i <= n; i++) {
            options[i] = options[i - 1] + options[i - 2];
        }
        return options[n];
    }
}
