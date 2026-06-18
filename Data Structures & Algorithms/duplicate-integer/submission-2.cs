public class Solution {
    public bool hasDuplicate(int[] nums) {

        bool result = false;
        foreach(int n in nums){
            int numberofn = nums.Where(num=>num==n).ToList().Count;
            if (numberofn>1) result = result || true;
        }

        return result;
        
    }
}