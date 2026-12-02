public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        for(var i=0;i<nums.Length;i++){
           for(var j=0;j<nums.Length;j++){
               if(i!=j && nums[i]+nums[j]-target==0){
                   return new int[2]{i,j};
               }
            } 
        }
        return new int[2]{0,1};
    }
}
