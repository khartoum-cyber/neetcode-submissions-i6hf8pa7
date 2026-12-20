public class Solution 
{
    public List<string> LetterCombinations(string digits) 
    {
        Dictionary<char, string> map = new()
        {
            ['2'] = "abc",
            ['3'] = "def",
            ['4'] = "ghi",
            ['5'] = "jkl",
            ['6'] = "mno",
            ['7'] = "pqrs",
            ['8'] = "tuv",
            ['9'] = "wxyz"
        };

        List<string> res = new();
        StringBuilder letters = new();

        if (digits.Length == 0)
            return res;

        Backtrack(0);

        return res;

        void Backtrack(int index)
        {
            if(letters.Length == digits.Length)
            {
                res.Add(letters.ToString());
                return;
            }

            foreach(char c in map[digits[index]])
            {
                letters.Append(c);

                Backtrack(index + 1);

                letters.Length--;
            }
        }
    }
}
