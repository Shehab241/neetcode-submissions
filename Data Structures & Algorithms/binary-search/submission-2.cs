public class Solution {
    public int Search(int[] nums, int target) {
        int r = nums.Length-1;
        int l = 0;
        while (l <= r) {
            int mid = (l + r) / 2;
            if (nums[mid] == target) {
                return mid;
                break;
            } else if (nums[mid] < target) {
                l = mid + 1;
            } else {
                r = mid - 1;
            }
            
        }
        return -1;
    }
}
