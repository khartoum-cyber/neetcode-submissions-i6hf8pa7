public class Solution 
{
    public List<List<int>> SubsetsWithDup(int[] nums) 
    {
        List<List<int>> res = new();
        List<int> path = new();
        Array.Sort(nums);

        Backtrack(0);

        return res;

        void Backtrack(int index)
        {
            res.Add(new List<int>(path));

            for(int i = index; i < nums.Length; i++)
            {
                if(i > index && nums[i] == nums[i - 1])
                    continue;

                path.Add(nums[i]);

                Backtrack(i + 1);

                path.RemoveAt(path.Count - 1);
            }
        }
    }
}
