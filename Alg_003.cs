public class Alg_003
{
    public int MySolution(string s)
    {
        Dictionary<int, char> tmp = new Dictionary<int, char>();
        int max = 0;

        int left = 0;
        for (int right = 0; right < s.Length; right++)
        {
            while (tmp.ContainsValue(s[right]))
            {
                tmp.Remove(left);
                left++;
            }

            tmp.Add(right, s[right]);
            max = Math.Max(max, right - left + 1);

        }

        return max;
    }


    public int TheirSolution1(string s)
    {
        HashSet<char> tmp = new HashSet<char>();
        int left = 0;
        int max = 0;

        for (int right = 0; right < s.Length; right++)
        {
            while (tmp.Contains(s[right]))
            {
                tmp.Remove(s[left]);
                left++;
            }

            tmp.Add(s[right]);
            max = Math.Max(max, right - left + 1);
        }

        return max;
    }

    // public int BestSolution(string s)
    // {
    //     Span<char> tmp = stackalloc char[128];
    //     int left = 0;
    //     int max = 0;

    //     for (int right = 0; right < s.Length; right++)
    //     {
    //         while (tmp.Contains(s[left]))
    //         {
    //             tmp.
    //         }
    //     }
    // }

    public int BestSolution(string s)
    {
        Span<int> tmp = stackalloc int[128];
        int left = 0;
        int max = 0;

        for (int right = 0; right < s.Length; right++)
        {
            var ch = s[right];
            if (tmp[ch] > left)
            {
                left = tmp[ch];
            }

            tmp[ch] = right + 1;
            max = Math.Max(max, right - left + 1);
        }

        return max;
    }
}