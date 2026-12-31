// Definition for a pair
// public class Pair {
//     public int Key;
//     public string Value;
//
//     public Pair(int key, string value) {
//         Key = key;
//         Value = value;
//     }
// }
public class Solution 
{
    public List<List<Pair>> InsertionSort(List<Pair> pairs) 
        {
                List<List<Pair>> res = new();

                        if(pairs.Count == 0)
                                    return res;

                                            res.Add(new List<Pair>(pairs));

                                                    for(int i = 1; i < pairs.Count; i++)
                                                            {
                                                                        int j = i;

                                                                                    while(j > 0 && pairs[j].Key < pairs[j - 1].Key)
                                                                                                {
                                                                                                                (pairs[j], pairs[j - 1]) = (pairs[j - 1], pairs[j]);
                                                                                                                                j--;

                                                                                                                                            }
                                                                                                                                                        
                                                                                                                                                                    res.Add(new List<Pair>(pairs));
                                                                                                                                                                            }

                                                                                                                                                                                    return res;
                                                                                                                                                                                        }
                                                                                                                                                                                        }