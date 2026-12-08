public class Solution {
    public int CalPoints(string[] operations) {
        Stack<int> s = new Stack<int>();
        foreach (string operation in operations) {
            if (int.TryParse(operation, out int number)) {
                s.Push(number); //s=(1,2)  
            }else if (operation=="+"){
                int score1=s.Pop();
                int score2=s.Pop();
                int sum=score1+score2;
                s.Push(score2);
                s.Push(score1);
                s.Push(sum);
            }else if(operation=="C"){
                s.Pop();
            }else if (operation=="D"){
                int num=s.Pop();
                int doubl=num*2;
                s.Push(num);
                s.Push(doubl);
            }
        }
        int rec = s.Sum();
        return rec;
    }
}