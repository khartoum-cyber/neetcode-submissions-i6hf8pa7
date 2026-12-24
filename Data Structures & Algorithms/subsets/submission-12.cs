public class Solution 
{
    public List<List<int>> Subsets(int[] nums) 
        {
                List<List<int>> res = new();
                        List<int> path = new();

                                Backtrack(0);

                                        return res;

                                                void Backtrack(int index)
                                                        {
                                                                    res.Add(new List<int>(path));

                                                                                for(int i = index; i < nums.Length; i++)
                                                                                            {
                                                                                                            path.Add(nums[i]);

                                                                                                                            Backtrack(i + 1);

                                                                                                                                            path.RemoveAt(path.Count - 1);
                                                                                                                                                        }
                                                                                                                                                                }
                                                                                                                                                                    }
                                                                                                                                                                    }