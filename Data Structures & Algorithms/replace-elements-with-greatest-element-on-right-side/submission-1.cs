public class Solution {
    public int[] ReplaceElements(int[] arr) {
        int n=arr.Length;
        int[] ans=new int[n];
        int rightmax=-1;
        for(int i=n-1;i>=0;i--){
            ans[i]=rightmax;
            rightmax=Math.Max(arr[i],rightmax);
        }
        return ans;
    }
}