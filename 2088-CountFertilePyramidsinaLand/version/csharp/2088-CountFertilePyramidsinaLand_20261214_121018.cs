// Last updated: 14/12/2026, 12:10:18
1public class Solution {
2    public int CountPyramids(int[][] grid) {
3        int m = grid.Length;
4        int n = grid[0].Length;
5
6        int[,] dp = new int[m, n]; // representation of the height of pyramid a cell can support
7        int count = 0;
8
9        // UPRIGHT PYRAMIDS
10        for (int i = m - 1; i >= 0; i--)
11        {
12            for (int j = 0; j < n; j++)
13            {
14                if (grid[i][j] == 0) // cant be pyramid there
15                {
16                    dp[i, j] = 0;
17                }
18                else if (i == m - 1 || j == 0 || j == n - 1)
19                {
20                    //
21                    dp[i, j] = 1;
22                }
23                else
24                {
25                    // can only be a pyramid if cell, left and right all are at least 1 in layer above if they are > 1 can be multiple pyramids
26                    dp[i, j] = Math.Min(Math.Min(dp[i + 1, j - 1], dp[i + 1, j]),dp[i + 1, j + 1]) + 1;
27                     // height of 1 is a single cell, 
28                    count += dp[i, j] - 1;
29                }
30            }
31        }
32
33        // UPSIDE-DOWN PYRAMIDS
34        dp = new int[m, n]; // reset dp array
35
36        for (int i = 0; i < m; i++)
37        {
38            for (int j = 0; j < n; j++)
39            {
40                if (grid[i][j] == 0)
41                {
42                    dp[i, j] = 0;
43                }
44                else if (i == 0 || j == 0 || j == n - 1)
45                {
46                    dp[i, j] = 1;
47                }
48                else
49                {
50                    // same but flip the direction compared to other loop
51                    dp[i, j] = Math.Min(Math.Min(dp[i - 1, j - 1], dp[i - 1, j]),dp[i - 1, j + 1]) + 1;
52                    count += dp[i, j] - 1;
53                }
54            }
55        }
56
57        return count;
58    }
59}