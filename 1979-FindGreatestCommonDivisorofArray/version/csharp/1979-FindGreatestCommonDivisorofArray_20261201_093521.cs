// Last updated: 01/12/2026, 09:35:21
1public class Solution {
2    public int FindGCD(int[] nums) {
3        int min = int.MaxValue;
4        int max = int.MinValue;
5        int res = 0;
6
7        foreach (int num in nums)
8        {
9            min = Math.Min(min, num);
10            max = Math.Max(max, num);
11        }
12
13        // calc gcd with euclidean algo
14        while (max != 0)
15        {
16            res = min % max;
17            min = max;
18            max = res;
19        }
20
21        return min;
22    }
23}