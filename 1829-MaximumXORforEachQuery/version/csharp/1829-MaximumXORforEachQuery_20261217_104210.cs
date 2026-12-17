// Last updated: 17/12/2026, 10:42:10
1public class Solution {
2    public int[] GetMaximumXor(int[] nums, int maximumBit) {
3        int mask = (1 << maximumBit) - 1;
4
5        int n = nums.Length;
6        int[] max = new int[n];
7
8        int curr = 0;
9
10        for (int i = 0; i < n; i++)
11        {
12            curr ^= nums[i];
13            max[n-i-1] = ~curr & mask; // flip bits and use mask to get max xor store in reverse order 
14        }
15
16        return max;
17    }
18}