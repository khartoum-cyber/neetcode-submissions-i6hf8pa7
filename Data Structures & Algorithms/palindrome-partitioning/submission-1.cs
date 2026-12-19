public class Solution 
{
    public List<List<string>> Partition(string s) 
    {
        List<List<string>> res = new();
        List<string> path = new();

        Backtrack(0);

        return res;

        void Backtrack(int index)
        {
            if(index == s.Length)
            {
                res.Add(new List<string>(path));
                return;
            }

            for(int i = index; i < s.Length; i++)
            {
                if(!IsPalindrome(s, index, i))
                    continue;
                
                path.Add(s[index..(i + 1)]);

                Backtrack(i + 1);

                path.RemoveAt(path.Count - 1);
            }
        }

        bool IsPalindrome(string s, int start, int end)
        {
            while(start < end)
            {
                if(s[start] != s[end])
                    return false;
                
                start++;
                end--;
            }

            return true;
        }
    }
}
