public class Solution 
{
public bool IsPalindrome(string s)
{
    return Check(s, 0, s.Length - 1);
}

private bool Check(string s, int left, int right)
{
    while (left < right)
    {
        if (!char.IsLetterOrDigit(s[left]))
        {
            left++;
            continue;
        }

        if (!char.IsLetterOrDigit(s[right]))
        {
            right--;
            continue;
        }

        if (char.ToLowerInvariant(s[left]) != char.ToLowerInvariant(s[right]))
            return false;

        left++;
        right--;
    }

    return true;
}
}
