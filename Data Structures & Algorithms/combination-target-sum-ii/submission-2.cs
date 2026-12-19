public class Solution 
{
    public List<List<int>> CombinationSum2(int[] candidates, int target) 
    {
        List<List<int>> res = new();
        List<int> path = new();
        Array.Sort(candidates);

        Backtrack(0);

        return res;

        void Backtrack(int index)
        {
            if(path.Sum() == target)
            {
                res.Add(new List<int>(path));
                return;
            }

            if(path.Sum() > target)
            {
                return;
            }

            for(int i = index; i < candidates.Length; i++)
            {
                if(i > index && candidates[i] == candidates[i - 1])
                    continue;
                
                path.Add(candidates[i]);

                Backtrack(i + 1);

                path.RemoveAt(path.Count - 1);
            }
        }
    }
}
