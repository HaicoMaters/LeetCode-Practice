// Last updated: 04/12/2026, 08:50:09
1public class Solution {
2    public int FirstMatchingIndex(string s) {
3        int n = s.Length;
4
5        for (int i = 0; i < n; i++)
6        {
7            if (s[i] == s[n-i-1]) return i;
8        }
9
10        return -1;
11    }
12}