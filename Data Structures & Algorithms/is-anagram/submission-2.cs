public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
            return false;
         Dictionary<char, int> char1 = new Dictionary<char, int>();
         Dictionary<char, int> char2 = new Dictionary<char, int>();
        foreach(char c in s)
        {
            if (char1.ContainsKey(c))
            {
                char1[c]++;
            }
            else
            {
                char1[c] = 1;
            }
        }
        foreach (char c in t)
        {
            if (char2.ContainsKey(c))
            {
                char2[c]++;
            }
            else
            {
                char2[c] = 1;
            }
        }
        for(int i = 0; i < s.Length; i++)
        {
            if (!char2.ContainsKey(s[i]) || char1[s[i]] != char2[s[i]])
            {
                return false;
                break;
            }
        }
       return true;
        
    }
}
