public class Solution {
    public int LongestConsecutive(int[] nums) {
        HashSet<int> set = new HashSet<int>(nums);
        int maxlengh=0;
        foreach(int num in set){
            if (!set.Contains(num-1)){
                int current=num;
                int length=1;
                while(set.Contains(current+1)){
                    current++;
                    length++;
                }
                maxlengh = Math.Max(maxlengh, length);
            }
        }
        return maxlengh;
    }
}
