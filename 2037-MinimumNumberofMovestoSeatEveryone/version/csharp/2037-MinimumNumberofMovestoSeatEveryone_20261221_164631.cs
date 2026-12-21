// Last updated: 21/12/2026, 16:46:31
1public class Solution {
2    public int MinMovesToSeat(int[] seats, int[] students) {
3        int moves = 0;
4
5        Array.Sort(seats);
6        Array.Sort(students);
7
8        for (int i = 0; i < seats.Length; i++)
9        {
10            moves += Math.Abs(seats[i] - students[i]);
11        }
12
13        return moves;
14    }
15}