public class Solution {
    public int FindPeakElement(int[] nums) {
        return BinSearch(0, nums.Length - 1, nums);
    }

    public int BinSearch(int start, int end, int[] nums)
    {
        if(start == end)
        {
            return start;
        }

        var med = start + (end - start) / 2;
        if((med == start && nums[med + 1] < nums[med]) 
            || (med == end && nums[med - 1] < nums[med]) 
            || (med != start && med != end && nums[med - 1] < nums[med] && nums[med + 1] < nums[med]))
        {
            return med;
        }
        
        if(nums[med] < nums[med + 1])
        {
            return BinSearch(med + 1, end, nums);
        }

        return BinSearch(start, med - 1, nums);
    }
}