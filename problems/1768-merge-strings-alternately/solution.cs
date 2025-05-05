public class Solution {
    public string MergeAlternately(string word1, string word2) {
        int n = word1.Length>word2.Length?word2.Length:word1.Length;
        StringBuilder sb = new StringBuilder();
        int i=0;
        for(;i < n; i++){
            sb.Append(word1[i]).Append(word2[i]);
        }
        for(;i < word1.Length; i++){
            sb.Append(word1[i]);
        }
        for(;i < word2.Length; i++){
            sb.Append(word2[i]);
        }
        return sb.ToString();
    }
}
