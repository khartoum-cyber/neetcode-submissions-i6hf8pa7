public class Solution 
{
    public List<List<string>> SolveNQueens(int n) 
    {
        List<List<string>> res = new();

        HashSet<int> columns = new();
        HashSet<int> diagonals = new();
        HashSet<int> antiDiagonals = new();

        char[][] board = new char[n][];

        for(int i = 0; i < n; i++)
        {
            board[i] = Enumerable.Repeat('.', n).ToArray();
        }

        Backtrack(0);

        return res;

        void Backtrack(int row)
        {
            if(row == n)
            {
                res.Add(board.Select(r => new string(r)).ToList());
                return;
            }

            for(int col = 0; col < n; col++)
            {
                int diagonal = row - col;
                int antiDiagonal = row + col;

                if(columns.Contains(col) ||
                    diagonals.Contains(diagonal) ||
                    antiDiagonals.Contains(antiDiagonal))
                {
                    continue;
                }

                board[row][col] = 'Q';

                columns.Add(col);
                diagonals.Add(diagonal);
                antiDiagonals.Add(antiDiagonal);

                Backtrack(row + 1);

                board[row][col] = '.';

                columns.Remove(col);
                diagonals.Remove(diagonal);
                antiDiagonals.Remove(antiDiagonal);
            }
        }
    }
}
