public class Solution {
    public static int ReverseOneLiner(int num)
    {
        for (int result=0;; result = result * 10 + num % 10, num /= 10) if(num==0) return result;
        return 42;
    }
    public bool IsPalindrome(int x) {
        if(x < 0) return false;        
        
        if(ReverseOneLiner(x)==x) return true;
        return false;
    }
}
