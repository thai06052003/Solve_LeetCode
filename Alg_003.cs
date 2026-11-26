public class Alg_003
{
    public int MySolution(string s)
    {
        Dictionary<char, int> tmp = new Dictionary<char, int>();
        int max = 0;

        for (int i = 0; i < s.Length; i++)
        {
            if (!(tmp.ContainsKey(s[i])))
            {
                tmp[s[i]] = 1;
                continue;
            }

            max = max < tmp.Count ? tmp.Count : max;
            tmp.Clear();    // đoạn cần tối ưu
            tmp[s[i]] = 1;
        }

        return max < tmp.Count ? tmp.Count : max;
    }
}