// Last updated: 02/12/2026, 10:53:06
1public class Solution {
2    public string ClearDigits(string s) {
3        StringBuilder sb = new StringBuilder();
4        
5        foreach (char c in s)
6        {
7            if(c - '0' >= 0 && c - '0' < 10)
8            {
9                if (sb.Length > 0)
10                {
11                    sb.Remove(sb.Length - 1, 1);
12                }
13            }
14            else
15            {
16                sb.Append(c);
17            }
18        }
19
20        return sb.ToString();
21    }
22}