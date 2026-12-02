public class Solution {
    public static int ReverseOneLiner(int num)
    {
        for (int result=0;; result = result * 10 + num % 10, num /= 10) if(num==0) return result;
    }
    public bool IsPalindrome(int x) {
        return x >= 0 && ReverseOneLiner(x)==x;
    }
}
