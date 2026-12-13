public class Solution 
{
    public List<List<int>> CombinationSum(int[] nums, int target) 
    {
        List<List<int>> res = new();
        List<int> path = new();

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

            for(int i = index; i < nums.Length; i++)
            {
                path.Add(nums[i]);

                Backtrack(i);

                path.RemoveAt(path.Count - 1);
            }
        }
    }
}
