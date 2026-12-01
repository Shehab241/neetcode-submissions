public class Solution {
    public bool hasDuplicate(int[] nums) {
         Dictionary<int,bool> numbers=new Dictionary<int,bool>();
         for(int i=0;i<nums.Length;i++){
            if(numbers.ContainsKey(nums[i])){
                return true;
            }
                numbers.Add(nums[i],true);
         }
         return false;
         
    }
}