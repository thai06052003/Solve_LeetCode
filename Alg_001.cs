public class Alg_001
{
    public int[] Mysolution(int[] nums, int target)
    {
        if (nums.Length == 2) return [0, 1];

        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = i + 1; j < nums.Length; j++)
            {
                if (nums[i] + j == target)
                    return [i, j];
            }
        }

        return null;
    }

    public int[] TheirSolution(int[] nums, int target)
    {
        Dictionary<int, int> result = new Dictionary<int, int>();

        if (nums.Length == 2) return [0, 1];

        for (int i = 0; i < nums.Length; i++)
        {
            var findKey = target - nums[i];

            if (result.ContainsKey(findKey))
                return [result[findKey], i];

            result[nums[i]] = i;
        }

        return null;
    }

    public int[] BestSolution(int[] nums, int target)
    {
        if (nums.Length == 2) return [0, 1];
        int size = nums.Length;

        for (int i = 0; i < size / 2; i++)
        {
            for (int j = i + 1; j < size; j++)
            {
                if (nums[i] + nums[j] == target)
                    return [i, j];

                if (nums[size - 1 - i] + nums[size - 1 - j] == target)
                    return [(size - 1 - i), (size - 1 - j)];
            }
        }

        return null;
    }
}