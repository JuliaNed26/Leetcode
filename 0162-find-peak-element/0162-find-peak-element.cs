public class Solution {
    public int FindPeakElement(int[] nums) {
        var stack  = new Stack<int>();
        for(int i = 0; i < nums.Length; i++)
        {
            if(stack.Count == 0 || stack.Peek() <= nums[i])
            {
                stack.Push(nums[i]);
            }
            else
            {
                return i - 1;
            }
        }

        return nums.Length - 1;
    }
}