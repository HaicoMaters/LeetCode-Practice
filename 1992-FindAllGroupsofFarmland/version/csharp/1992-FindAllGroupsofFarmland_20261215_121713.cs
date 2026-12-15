// Last updated: 15/12/2026, 12:17:13
1public class Solution {
2    public int[][] FindFarmland(int[][] land) {
3        int m = land.Length;
4        int n = land[0].Length;
5        List<int[]> groups = new List<int[]>();
6
7        for (int i = 0; i < m; i++)
8        {
9            for (int j = 0; j < n; j++)
10            {
11                if (land[i][j] == 1)
12                {
13                    int ni = i;
14                    int nj = j;
15
16                    // plots are rectangular so easy to search
17                    while (ni + 1 < m && land[ni+1][j] == 1) ni++;
18                    while (nj + 1 < n && land[i][nj+1] == 1) nj++;
19
20                    // mark land as visited
21                    for (int k = i; k <= ni; k++)
22                    {
23                        for (int l = j; l <= nj; l++)
24                        {
25                            land[k][l] = 0;
26                        }
27                    }
28
29                    groups.Add(new int[]{i, j, ni, nj});
30                }
31
32            }
33        }
34
35        return groups.ToArray();
36    }
37}