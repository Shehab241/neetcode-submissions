public class Solution {
    public int MaxArea(int[] heights) {
        int l = 0;
        int r = heights.Length - 1;
        int maxArea = 0;
        for (int i = 0; i < heights.Length; i++) {
            int area = Math.Min(heights[l], heights[r]) * (r - l);
            maxArea = Math.Max(maxArea, area);
            if (heights[l] < heights[r]) {
                l++;
            } else {
                r--;
            }
        }
        return maxArea;
    }
}
