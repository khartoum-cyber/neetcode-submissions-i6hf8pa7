public class Solution 
{
    public List<List<int>> Combine(int n, int k) 
    {
        List<List<int>> res = new();
        List<int> path = new();

        Backtrack(1);

        return res;

        void Backtrack(int index)
        {
            if(path.Count == k)
            {
                res.Add(new List<int>(path));
                return;
            }

            for(int i = index; i <= n; i++)
            {
                path.Add(i);

                Backtrack(i + 1);

                path.RemoveAt(path.Count - 1);
            }
        }
    }
}