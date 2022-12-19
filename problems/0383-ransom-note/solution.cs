public class Solution {
    public bool CanConstruct(string ransomNote, string magazine) {
        
        List<char> usedLetters = new List<char>();
        
        foreach(char letter in ransomNote){
            if(!usedLetters.Contains(letter)){
                if(magazine.Count(f => f == letter) < ransomNote.Count(f => f == letter))return false; 
                usedLetters.Add(letter);
            }
        }
        return true;
    }
}
