public class Solution {
    public bool hasDuplicate(int[] nums) {
         Dictionary<int, bool> pairs = new Dictionary<int, bool>();
            for (int i = 0; i < nums.Length; i++)
            {
                if (pairs.ContainsKey(nums[i]))
                {
                   return true;
                }
                else
                {
                    pairs.Add(nums[i], true);
                }
                
            }
            return false;
    }
}