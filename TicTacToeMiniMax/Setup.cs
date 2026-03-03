namespace TicTacMiniMax
{
    internal class Setup
    {
        #region MINIMAX6x6

        public int MiniMax6x6Version(char[,] board, bool isMaximizing, int depth, int depthLimit, char aiSymbol, char oppSymbol, int alpha, int beta)
        {
            if (Terminal6x6(board, aiSymbol, oppSymbol))
            {
                int eval = Bewertung6x6Modified(board, aiSymbol, oppSymbol);

                if (eval == 0)
                    return 0;

                if (eval > 0)  // AI won
                    return eval + (depthLimit - depth);
                else  // Opponent won
                    return eval - (depthLimit - depth);
            }

            if (depth >= depthLimit)
            {
                return EvaluateBoard(board, aiSymbol, oppSymbol);
            }

            List<(int x, int y)> availableSpots = OrderMoves(avialbleMoves(board), board);

            if (isMaximizing)
            {
                int maxEval = int.MinValue;

                foreach (var move in availableSpots)
                {
                    board[move.x, move.y] = aiSymbol;

                    int eval = MiniMax6x6Version(board, false, depth + 1, depthLimit, aiSymbol, oppSymbol, alpha, beta);

                    board[move.x, move.y] = '*';

                    maxEval = Math.Max(maxEval, eval);
                    alpha = Math.Max(alpha, eval);

                    if (beta <= alpha)
                        break;
                }

                return maxEval;
            }
            else
            {
                int minEval = int.MaxValue;

                foreach (var move in availableSpots)
                {
                    board[move.x, move.y] = oppSymbol;

                    int eval = MiniMax6x6Version(board, true, depth + 1, depthLimit, aiSymbol, oppSymbol, alpha, beta);

                    board[move.x, move.y] = '*';

                    minEval = Math.Min(minEval, eval);
                    beta = Math.Min(beta, eval);

                    if (beta <= alpha)
                        break;
                }

                return minEval;
            }
        }

        public bool Terminal6x6(char[,] array, char sym1, char sym2)
        {
            if (Bewertung6x6Modified(array, sym1, sym2) != 0)
            {
                return true;
            }

            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (array[i, j] == '*')
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public int Bewertung6x6Modified(char[,] array, char symbole1, char symbole2)
        {
            //rows
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int start = 0; start < 3; start++)
                {
                    int result = DiagonalCheckerModified(array, i, start, 0, 1, symbole1, symbole2);
                    if (result != 0) return result;
                }
            }

            //columns
            for (int j = 0; j < array.GetLength(1); j++)
            {
                for (int start = 0; start < 3; start++)
                {
                    int result = DiagonalCheckerModified(array, start, j, 1, 0, symbole1, symbole2);
                    if (result != 0) return result;
                }
            }

            //6th pieces (Anti/Main)Diagonal
            for (int i = 0; i < 3; i++)
            {
                int result = DiagonalCheckerModified(array, i, i, 1, 1, symbole1, symbole2);
                if (result != 0) return result;

                result = DiagonalCheckerModified(array, i, 5 - i, 1, -1, symbole1, symbole2);
                if (result != 0) return result;
            }

            //5th pieces (Anti/Main)Diagonal
            for (int i = 0; i < 2; i++)
            {
                int result = DiagonalCheckerModified(array, i, i + 1, 1, 1, symbole1, symbole2);
                if (result != 0) return result;

                result = DiagonalCheckerModified(array, i + 1, i, 1, 1, symbole1, symbole2);
                if (result != 0) return result;

                result = DiagonalCheckerModified(array, i, 4 - i, 1, -1, symbole1, symbole2);
                if (result != 0) return result;

                result = DiagonalCheckerModified(array, i + 1, 5 - i, 1, -1, symbole1, symbole2);
                if (result != 0) return result;
            }

            //4 pieces (Anti/Main)Diagonal
            int result1 = DiagonalCheckerModified(array, 0, 2, 1, 1, symbole1, symbole2);
            if (result1 != 0) return result1;

            int result2 = DiagonalCheckerModified(array, 2, 0, 1, 1, symbole1, symbole2);
            if (result2 != 0) return result2;

            int result3 = DiagonalCheckerModified(array, 0, 3, 1, -1, symbole1, symbole2);
            if (result3 != 0) return result3;

            int result4 = DiagonalCheckerModified(array, 2, 5, 1, -1, symbole1, symbole2);
            if (result4 != 0) return result4;

            return 0; // No winner found
        }

        public int DiagonalCheckerModified(char[,] array, int startingRow, int startingCol, int rowStep, int colStep, char sym1, char sym2)
        {
            if (array[startingRow, startingCol] == '*') return 0;
            int loop = (array.GetLength(0) == 6) ? 4 : 3;

            int count = 1;
            int newRow = startingRow + rowStep;
            int newCol = startingCol + colStep;

            for (int i = 1; i < loop; i++)
            {
                if (array[startingRow, startingCol] == array[newRow, newCol])
                {
                    count++;
                }
                else
                {
                    break;
                }
                newRow += rowStep;
                newCol += colStep;
            }
            return DeclareWinnerModified(count == loop, array, startingRow, startingCol, sym1, sym2);
        }

        public int DeclareWinnerModified(bool flag, char[,] array, int x, int y, char sym1, char sym2)
        {
            if (flag)
            {
                if (array[x, y] == sym1)
                {
                    return 10000;
                }
                else if (array[x, y] == sym2)
                {
                    return -10000;
                }
            }
            return 0;
        }

        #endregion

        #region DepthLimit
        public List<(int x, int y)> OrderMoves(List<(int x, int y)> moves, char[,] board)
        {
            int centerX = board.GetLength(0) / 2;
            int centerY = board.GetLength(1) / 2;

            moves.Sort((a, b) =>
            {
                int ValDistA = Math.Abs(a.x - centerX) + Math.Abs(a.y - centerY);
                int ValDistB = Math.Abs(b.x - centerX) + Math.Abs(b.y - centerY);
                return ValDistA.CompareTo(ValDistB);
            });
            return moves;
        }

        private int EvaluateBoard(char[,] board, char aiSymbol, char oppSymbol)
        {
            int score = 0;

            int openThreeInRow = 180;
            int semiOpenThreeInRow = 150;
            int openTwoInRow = 70;
            int semiOpenTwoInRow = 35;

            int oppOpenThreeInRow = 180;      
            int oppSemiOpenThreeInRow = 150; 
            int oppOpenTwoInRow = 70;        
            int oppSemiOpenTwoInRow = 35;    

            int innerZoneBonus = 15;          
            int middleZoneBonus = 10;        

            var aiThreats = CountOpenEndedLines(board, aiSymbol, 3);
            score += openThreeInRow * aiThreats.Open;
            score += semiOpenThreeInRow * aiThreats.SemiOpen;

            var aiTwos = CountOpenEndedLines(board, aiSymbol, 2);
            score += openTwoInRow * aiTwos.Open;
            score += semiOpenTwoInRow * aiTwos.SemiOpen;

            score += innerZoneBonus * CountInnerZone(board, aiSymbol);
            score += middleZoneBonus * CountMiddleZone(board, aiSymbol);

            var oppThreats = CountOpenEndedLines(board, oppSymbol, 3);
            score -= oppOpenThreeInRow * oppThreats.Open;
            score -= oppSemiOpenThreeInRow * oppThreats.SemiOpen;

            var oppTwos = CountOpenEndedLines(board, oppSymbol, 2);
            score -= oppOpenTwoInRow * oppTwos.Open;
            score -= oppSemiOpenTwoInRow * oppTwos.SemiOpen;

            
            score -= innerZoneBonus * CountInnerZone(board, oppSymbol);  
            score -= middleZoneBonus * CountMiddleZone(board, oppSymbol); 

            return score;
        }
        private (int Open, int SemiOpen, int Blocked) CountOpenEndedLines(char[,] board, char symbol, int targetCount)
        {
            int open = 0;
            int semiOpen = 0;
            int blocked = 0;
            int rows = board.GetLength(0);
            int cols = board.GetLength(1);

            Direction[] directions = { Direction.Horizontal, Direction.Vertical, Direction.MainDiagonal, Direction.AntiDiagonal };

            foreach (var direction in directions)
            {
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        if (CheckSequence(board, symbol, targetCount, i, j, direction))
                        {
                            bool beforeOpen = IsSquareEmpty(board, i - direction.RowStep, j - direction.ColStep);
                            bool afterOpen = IsSquareEmpty(board, i + targetCount * direction.RowStep, j + targetCount * direction.ColStep);

                            if (beforeOpen && afterOpen)
                                open++;
                            else if (beforeOpen || afterOpen)
                                semiOpen++;
                            else
                                blocked++;
                        }
                    }
                }
            }

            return (open, semiOpen, blocked);
        }
        private bool IsSquareEmpty(char[,] board, int row, int col)
        {
            int rows = board.GetLength(0);
            int cols = board.GetLength(1);

            if (row < 0 || row >= rows || col < 0 || col >= cols)
                return false; 

            return board[row, col] == '*';
        }

        private bool CheckSequence(char[,] board, char symbol, int targetCount, int startRow, int startCol, Direction direction)
        {
            int rows = board.GetLength(0);
            int cols = board.GetLength(1);

            for (int step = 0; step < targetCount; step++)
            {
                int row = startRow + step * direction.RowStep;
                int col = startCol + step * direction.ColStep;

                if (row < 0 || row >= rows || col < 0 || col >= cols || board[row, col] != symbol)
                    return false;
            }

            return true;
        }

        private struct Direction
        {
            public int RowStep;
            public int ColStep;

            public Direction(int rowStep, int colStep)
            {
                RowStep = rowStep;
                ColStep = colStep;
            }

            public static readonly Direction Horizontal = new Direction(0, 1);
            public static readonly Direction Vertical = new Direction(1, 0);
            public static readonly Direction MainDiagonal = new Direction(1, 1);
            public static readonly Direction AntiDiagonal = new Direction(1, -1);
        }

        private int CountInnerZone(char[,] board, char symbol)
        {
            int count = 0;
            if (board[2, 2] == symbol) count++;
            if (board[2, 3] == symbol) count++;
            if (board[3, 2] == symbol) count++;
            if (board[3, 3] == symbol) count++;
            return count;
        }

        private int CountMiddleZone(char[,] board, char symbol)
        {
            int count = 0;

            if (board[1, 1] == symbol) count++;
            if (board[1, 2] == symbol) count++;
            if (board[1, 3] == symbol) count++;
            if (board[1, 4] == symbol) count++;

            if (board[2, 1] == symbol) count++;
            if (board[2, 4] == symbol) count++;
            if (board[3, 1] == symbol) count++;
            if (board[3, 4] == symbol) count++;

            if (board[4, 1] == symbol) count++;
            if (board[4, 2] == symbol) count++;
            if (board[4, 3] == symbol) count++;
            if (board[4, 4] == symbol) count++;

            return count;
        }

        #endregion

        #region MINIMAX3x3

        public bool Terminal(char[,] array, char sym1, char sym2)
        {
            if (Bewertung3x3Modified(array, sym1, sym2) != 0)
                return true;

            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (array[i, j] == '*')
                        return false;
                }
            }

            return true;
        }

        public int Bewertung3x3Modified(char[,] array, char symbole1, char symbole2)
        {
            //rows
            for (int i = 0; i < array.GetLength(0); i++)
            {
                int result1 = DiagonalCheckerModified(array, i, 0, 0, 1, symbole1, symbole2);
                if (result1 != 0) return result1;
            }

            //columns
            for (int j = 0; j < array.GetLength(1); j++)
            {
                int result2 = DiagonalCheckerModified(array, 0, j, 1, 0, symbole1, symbole2);
                if (result2 != 0) return result2;
            }

            //erster diagonal
            int result3 = DiagonalCheckerModified(array, 0, 0, 1, 1, symbole1, symbole2);
            if (result3 != 0) return result3;

            //zweite diagonal
            int result4 = DiagonalCheckerModified(array, 0, 2, 1, -1, symbole1, symbole2);
            if (result4 != 0) return result4;

            return 0;
        }

        public (int x, int y) GetBestMove(char[,] array, int depthLimit, char sym1, char sym2)
        {
            List<(int x, int y)> avialableSpots = avialbleMoves(array);
            List<int> Values = new List<int>();
            int value = 0;

            bool maximizing = true;

            for (int i = 0; i < avialableSpots.Count; i++)
            {
                int cordx = avialableSpots[i].x;
                int cordy = avialableSpots[i].y;

                array[cordx, cordy] = sym1;

                if (array.GetLength(0) == 6)
                {
                    value = MiniMax6x6Version(array, !maximizing, 0, depthLimit, sym1, sym2, int.MinValue, int.MaxValue);
                }
                else
                {
                    value = MiniMax(array, !maximizing, sym1, sym2);
                }

                array[cordx, cordy] = '*';
                Values.Add(value);
            }

            int max = 0;

            for (int i = 1; i < Values.Count; i++)
            {
                if (Values[i] > Values[max])
                {
                    max = i;
                }
            }

            int cordOfBestMovex = avialableSpots[max].x;
            int cordOfBestMovey = avialableSpots[max].y;

            Console.WriteLine($"All move values: [{string.Join(", ", Values)}]");
            Console.WriteLine($"Selected index: {max}, Selected value: {Values[max]}");
            Console.WriteLine($"Move coordinates: ({cordOfBestMovex}, {cordOfBestMovey})");
            return (cordOfBestMovex, cordOfBestMovey);
        }

        public List<(int x, int y)> avialbleMoves(char[,] array)
        {
            List<(int x, int y)> avialableSpots = new List<(int, int)>();

            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (array[i, j] == '*')
                    {
                        avialableSpots.Add((i, j));
                    }
                }
            }
            return avialableSpots;
        }

        public int MiniMax(char[,] array, bool isMiniMaxing, char sym1, char sym2)
        {
            List<(int x, int y)> avialableSpots = new List<(int, int)>();
            int value;

            if (Terminal(array, sym1, sym2))
            {
                int eval = Bewertung3x3Modified(array, sym1, sym2);

                if (eval == 0 && avialbleMoves(array).Count == 0)
                {
                    return 0;
                }
                return eval;
            }

            if (isMiniMaxing)
            {
                value = int.MinValue;

                avialableSpots = avialbleMoves(array);
                for (int i = 0; i < avialableSpots.Count; i++)
                {
                    int cordx = avialableSpots[i].x;
                    int cordy = avialableSpots[i].y;
                    array[cordx, cordy] = sym1;

                    value = Math.Max(value, MiniMax(array, false, sym1, sym2));
                    array[cordx, cordy] = '*';
                }
                return value;

            }
            else
            {
                value = int.MaxValue;
                avialableSpots = avialbleMoves(array);
                for (int i = 0; i < avialableSpots.Count; i++)
                {
                    int cordx = avialableSpots[i].x;
                    int cordy = avialableSpots[i].y;
                    array[cordx, cordy] = sym2;

                    value = Math.Min(value, MiniMax(array, true, sym1, sym2));
                    array[cordx, cordy] = '*';
                }
                return value;
            }
        }
        #endregion

        #region WPF Helper Methods

        public (bool gameEnded, int winner) DeclareWinnerWPF(bool flag, char[,] array, int x, int y, char sym1, char sym2, string[] players)
        {
            if (flag)
            {
                if (array[x, y] == sym1)
                {
                    return (true, 1);
                }
                else if (array[x, y] == sym2)
                {
                    return (true, 2);
                }
            }
            return (false, 0);
        }
        public bool Bewertung3x3WPF(char[,] array, char symbole1, char symbole2, string[] players, out int winner)
        {
            winner = 0;

            //rows
            for (int i = 0; i < array.GetLength(0); i++)
            {
                int result = DiagonalCheckerModifiedWPF(array, i, 0, 0, 1, symbole1, symbole2, players, out int w);
                if (result != 0)
                {
                    winner = w;
                    return false;
                }
            }

            //columns
            for (int j = 0; j < array.GetLength(1); j++)
            {
                int result = DiagonalCheckerModifiedWPF(array, 0, j, 1, 0, symbole1, symbole2, players, out int w);
                if (result != 0)
                {
                    winner = w;
                    return false;
                }
            }

            //main diagonal
            int diagResult = DiagonalCheckerModifiedWPF(array, 0, 0, 1, 1, symbole1, symbole2, players, out int winnerDiag);
            if (diagResult != 0)
            {
                winner = winnerDiag;
                return false;
            }

            //anti diagonal
            int antiDiagResult = DiagonalCheckerModifiedWPF(array, 0, 2, 1, -1, symbole1, symbole2, players, out int winnerAntiDiag);
            if (antiDiagResult != 0)
            {
                winner = winnerAntiDiag;
                return false;
            }

            // Check for draw
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (array[i, j] == '*')
                    {
                        return true; // continues
                    }
                }
            }

            winner = 0; // Draw
            return false;
        }

        public bool Bewertung6x6WPF(char[,] array, char symbole1, char symbole2, string[] players, out int winner)
        {
            winner = 0;

            //rows
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int start = 0; start < 3; start++)
                {
                    int result = DiagonalCheckerModifiedWPF(array, i, start, 0, 1, symbole1, symbole2, players, out int w);
                    if (result != 0)
                    {
                        winner = w;
                        return false;
                    }
                }
            }

            //columns
            for (int j = 0; j < array.GetLength(1); j++)
            {
                for (int start = 0; start < 3; start++)
                {
                    int result = DiagonalCheckerModifiedWPF(array, start, j, 1, 0, symbole1, symbole2, players, out int w);
                    if (result != 0)
                    {
                        winner = w;
                        return false;
                    }
                }
            }

            //6th pieces (Anti/Main)Diagonal
            for (int i = 0; i < 3; i++)
            {
                int result = DiagonalCheckerModifiedWPF(array, i, i, 1, 1, symbole1, symbole2, players, out int w);
                if (result != 0)
                {
                    winner = w;
                    return false;
                }

                result = DiagonalCheckerModifiedWPF(array, i, 5 - i, 1, -1, symbole1, symbole2, players, out w);
                if (result != 0)
                {
                    winner = w;
                    return false;
                }
            }

            //5th pieces (Anti/Main)Diagonal
            for (int i = 0; i < 2; i++)
            {
                int result = DiagonalCheckerModifiedWPF(array, i, i + 1, 1, 1, symbole1, symbole2, players, out int w);
                if (result != 0)
                {
                    winner = w;
                    return false;
                }

                result = DiagonalCheckerModifiedWPF(array, i + 1, i, 1, 1, symbole1, symbole2, players, out w);
                if (result != 0)
                {
                    winner = w;
                    return false;
                }

                result = DiagonalCheckerModifiedWPF(array, i, 4 - i, 1, -1, symbole1, symbole2, players, out w);
                if (result != 0)
                {
                    winner = w;
                    return false;
                }

                result = DiagonalCheckerModifiedWPF(array, i + 1, 5 - i, 1, -1, symbole1, symbole2, players, out w);
                if (result != 0)
                {
                    winner = w;
                    return false;
                }
            }

            //4 pieces (Anti/Main)Diagonal
            int result1 = DiagonalCheckerModifiedWPF(array, 0, 2, 1, 1, symbole1, symbole2, players, out int w1);
            if (result1 != 0)
            {
                winner = w1;
                return false;
            }

            int result2 = DiagonalCheckerModifiedWPF(array, 2, 0, 1, 1, symbole1, symbole2, players, out int w2);
            if (result2 != 0)
            {
                winner = w2;
                return false;
            }

            int result3 = DiagonalCheckerModifiedWPF(array, 0, 3, 1, -1, symbole1, symbole2, players, out int w3);
            if (result3 != 0)
            {
                winner = w3;
                return false;
            }

            int result4 = DiagonalCheckerModifiedWPF(array, 2, 5, 1, -1, symbole1, symbole2, players, out int w4);
            if (result4 != 0)
            {
                winner = w4;
                return false;
            }

            // Check for draw
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    if (array[i, j] == '*')
                    {
                        return true; // continues
                    }
                }
            }

            winner = 0; // Draw
            return false;
        }

        private int DiagonalCheckerModifiedWPF(char[,] array, int startingRow, int startingCol, int rowStep, int colStep, char sym1, char sym2, string[] players, out int winner)
        {
            winner = 0;
            if (array[startingRow, startingCol] == '*') return 0;

            int loop = (array.GetLength(0) == 6) ? 4 : 3;
            int count = 1;
            int newRow = startingRow + rowStep;
            int newCol = startingCol + colStep;

            for (int i = 1; i < loop; i++)
            {
                if (array[startingRow, startingCol] == array[newRow, newCol])
                {
                    count++;
                }
                else
                {
                    break;
                }
                newRow += rowStep;
                newCol += colStep;
            }

            if (count == loop)
            {
                winner = (array[startingRow, startingCol] == sym1) ? 1 : 2;
                return 1; // Game ended
            }

            return 0; // No winner
        }

        #endregion
    }
}