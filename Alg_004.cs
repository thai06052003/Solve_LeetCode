public class Alg_004
{
    public double MySolution(int[] nums1, int[] nums2)
    {
        int size1 = nums1.Length;
        int size2 = nums2.Length;

        HashSet<int> tmp = new HashSet<int>();

        if (0 < size1 && size1 <= 1000)
        {
            tmp.Add(nums1[0]);
            tmp.Add(nums1[size1 - 1]);
        }
        if (0 < size2 && size2 <= 1000)
        {
            tmp.Add(nums2[0]);
            tmp.Add(nums2[size2 - 1]);
        }

        return (tmp.Max() + tmp.Min()) / 2.0;
    }
}