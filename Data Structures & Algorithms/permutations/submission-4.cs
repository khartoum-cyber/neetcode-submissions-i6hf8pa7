public class Solution 
{
    public List<List<int>> Permute(int[] nums) 
    {
        List<List<int>> res = new();
        List<int> path = new();
        bool[] used = new bool[nums.Length];

        Backtrack(0);

        return res;

        void Backtrack(int index)
        {
            if(path.Count == nums.Length)
            {
                res.Add(new List<int>(path));
                return;
            }

            for(int i = 0; i < nums.Length; i++)
            {
                if(!used[i])
                {
                    path.Add(nums[i]);
                    used[i] = true;

                    Backtrack(i);

                    path.RemoveAt(path.Count - 1);
                    used[i] = false;
                }
            }
        }
    }
}
