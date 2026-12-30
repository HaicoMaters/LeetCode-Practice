// Last updated: 30/12/2026, 12:29:03
1class Solution {
2    public int peakValleyDifference(int[] nums) {
3        int peakSum = 0;
4        int valleySum = 0;
5
6        for (int i = 1; i < nums.length - 1; i++)
7        {
8            if (nums[i] > nums[i-1] && nums[i] > nums[i+1])
9            {
10                peakSum += nums[i];
11            }
12            else if (nums[i] < nums[i-1] && nums[i] < nums[i+1])
13            {
14                valleySum += nums[i];
15            }
16        }
17
18        return peakSum - valleySum;
19    }
20}