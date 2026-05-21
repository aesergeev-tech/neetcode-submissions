public class Solution {
    public bool hasDuplicate(int[] nums) {

        var dict = new Dictionary<int, int>();

        foreach(var x in nums){
            if(dict.TryGetValue(x, out var count)){
                return true;
            }
            else{
                dict[x] = 1;
            }
        }
        return false; 
        
    }
}