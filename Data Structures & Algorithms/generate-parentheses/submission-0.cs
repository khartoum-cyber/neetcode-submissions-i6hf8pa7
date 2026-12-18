public class Solution 
{  
    public List<string> GenerateParenthesis(int n) 
    {
        List<string> res = new();
        StringBuilder path = new();

        Backtrack(0, 0);

        return res;

        void Backtrack(int open, int close)
        {
            if(open == n && close == n)
            {
                res.Add(path.ToString());
                return;
            }

            if(open < n)
            {
                path.Append('(');

                Backtrack(open + 1, close);

                path.Length--;
            }

            if(close < open)
            {
                path.Append(')');

                Backtrack(open, close + 1);

                path.Length--;
            }
        }
    }
}
