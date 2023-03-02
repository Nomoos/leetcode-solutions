/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class Solution {
    public int MaxDepth(TreeNode root) {
        if(root==null){ return 0;}
        int maxLeft = 0;        
        int maxRight = 0;
        if(root.left != null){
            maxLeft = MaxDepth(root.left);  
        }
        if(root.right!=null){
            maxRight = MaxDepth(root.right); 
        }
        if(maxLeft>maxRight){
            return maxLeft+1;
        }
        return maxRight+1;
    }
}
