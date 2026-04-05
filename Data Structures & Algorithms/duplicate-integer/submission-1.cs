
public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> number = new  HashSet<int>();
        for(int i = 0 ; i < nums.Length ; i++)
        {
           bool IsDup = number.Add(nums[i]);
           if(!IsDup)
           {
                return true ;  
           }
           
        }
        return  false; 
    }
}