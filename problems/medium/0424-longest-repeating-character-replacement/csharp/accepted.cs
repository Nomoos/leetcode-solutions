public class Solution {
    public int CharacterReplacement(string s, int k) {
        Dictionary<char, int> count = new Dictionary<char, int>();
        int left = 0, maxCount = 0, maxLength = 0;

        for(int right = 0; right < s.Length; right++){
            
            if(!count.ContainsKey(s[right])){
                count[s[right]] = 0;
            }
            count[s[right]]++;
            maxCount = Math.Max(maxCount, count[s[right]]);

            if((right - left + 1) - maxCount > k){
                count[s[left]]--;
                left++;
            }
            maxLength = Math.Max(maxLength, right - left + 1);
        }
        return maxLength;
    }
}
