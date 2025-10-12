public class RemoveDuplicatesFromSortedArray
{
    public int RemoveDuplicates(int[] nums)
    {
        int swapIdx = 0;
        int k = 1;
        foreach (int num in nums)
        {
            if (nums[swapIdx] != num)
            {
                ++swapIdx;
                nums[swapIdx] = num;
                ++k;
            }
        }
        return k;
    }
}
