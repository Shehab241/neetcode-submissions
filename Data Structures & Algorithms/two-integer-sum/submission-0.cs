public class Solution {
    public int[] TwoSum(int[] nums, int target) {
       Dictionary<int,int>dic=new Dictionary<int,int>();
       for(int i=0;i<nums.Length;i++){
            dic[nums[i]]=i;
       }
       for(int i=0;i<nums.Length;i++){
        int diff=target-nums[i];
        if(dic.ContainsKey(diff)&&dic[diff]!=i){
                return new int[]{i,dic[diff]};
            }
       }
       return new int[0];
    }
}
