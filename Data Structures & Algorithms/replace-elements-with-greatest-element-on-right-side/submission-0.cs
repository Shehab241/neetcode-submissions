public class Solution {
    public int[] ReplaceElements(int[] arr) {
        int[] rec = new int[arr.Length];
        for (int i = 0; i < arr.Length; i++) {
            int maxnumber = -1;
            for (int j = i + 1; j < arr.Length; j++) {
                maxnumber = Math.Max(maxnumber, arr[j]);
            }
            rec[i] = maxnumber;
        }
        return rec;
    }
}