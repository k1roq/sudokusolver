int[,] board = new int[9, 9];
board[0, 0] = 6;
board[2, 0] = 5;
board[3, 0] = 8;
board[5, 0] = 9;
board[6, 0] = 2;
board[7, 0] = 3;
board[8, 0] = 1;
board[1, 1] = 8;
board[3, 1] = 3;
board[4, 1] = 2;
board[7, 1] = 7;
board[1, 2] = 9;
board[3, 2] = 1;
board[5, 2] = 7;
board[6, 2] = 6;
board[1, 3] = 5;
board[8, 3] = 3;
board[2, 4] = 6;
board[6, 4] = 1;
board[0, 5] = 9;
board[7, 5] = 6;
board[2, 6] = 3;
board[3, 6] = 7;
board[5, 6] = 8;
board[7, 6] = 9;
board[1, 7] = 1;
board[4, 7] = 6;
board[5, 7] = 4;
board[7, 7] = 2;
board[0, 8] = 4;
board[1, 8] = 6;
board[2, 8] = 9;
board[3, 8] = 5;
board[5, 8] = 2;
board[6, 8] = 8;
board[8, 8] = 7;
 
for(int row = 0; row < board.GetLength(0); row++){
    for(int col = 0; col < board.GetLength(1); col++){
        Console.Write(board[row, col]);
    }
    Console.WriteLine();
}
bool isValid(int[,] board, int row, int col, int number)
{
    for(row = 0; row < board.GetLength(0); row++){
        if(board[row, row] == board[row, row])
    }
}