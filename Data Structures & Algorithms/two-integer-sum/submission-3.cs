public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> seen = new Dictionary<int, int>();

        if(nums.Length == 0){
            return null;
        }

        for(int i = 0; i < nums.Length; i++){
            int find = target - nums[i];

            if(!seen.ContainsKey(find)){
                seen[nums[i]] = i;
            } else {
                return new int[] {seen[find], i};
            }
        }

        return new int[0];

    }
}
