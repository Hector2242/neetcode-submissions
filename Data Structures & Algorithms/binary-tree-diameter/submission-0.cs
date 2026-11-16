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

    int best = 0;

    public int DiameterOfBinaryTree(TreeNode root) {
         if(root == null){
            return 0;
        }

        int Height(TreeNode node) {
            if(node == null){
            return 0;
            }

            int left_depth = Height(node.left);
            int right_depth = Height(node.right);

            best = Math.Max(best, left_depth + right_depth);   // diameter: sum of both sides
            return 1 + Math.Max(left_depth, right_depth);  
        }

        Height(root);
        return best;

    }
}
