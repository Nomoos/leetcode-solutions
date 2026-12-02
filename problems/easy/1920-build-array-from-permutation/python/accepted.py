class Solution:
    def buildArray(self, nums: List[int]) -> List[int]:
        A = []
        for i in range(len(nums)):
            A.append(nums[nums[i]]);  
        return A;
