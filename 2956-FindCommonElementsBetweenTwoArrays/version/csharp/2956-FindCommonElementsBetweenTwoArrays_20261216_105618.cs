// Last updated: 16/12/2026, 10:56:18
1public class Solution {
2    public int[] FindIntersectionValues(int[] nums1, int[] nums2) {
3        int[] ans = new int[2];
4
5        HashSet<int> set1 = new HashSet<int>(nums1);
6        HashSet<int> set2 = new HashSet<int>(nums2);
7
8        foreach (int num in nums1)
9        {
10            if (set2.Contains(num)) ans[0]++;
11        }
12
13        foreach (int num in nums2)
14        {
15            if (set1.Contains(num)) ans[1]++;
16        }
17
18        return ans;
19    }
20}