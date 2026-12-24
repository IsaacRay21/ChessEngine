namespace ChessEngine.Core;

public class Board
{
    
    private const int Files = 8;
    private const int Ranks = 8;
    public Square[,] Squares;

    public Board()
    {
        Squares = new Square[Files, Ranks];
    }

    public void ImportFEN(string FEN)
    {
        string[] ranks = FEN.Split("/");
        for (int i = 0; i < 8; i++)
        {
            string currRank = ranks[i];
            for (int j = 0; j < 8; j++)
            {
                char currChar = currRank[j];
                if (char.IsDigit(currChar))
                {
                    j += (int)currChar;
                }
                else
                {
                    Square currSquare = Squares[i, j];
                    currSquare.Occupied = true;
                    Piece? newPiece = null;
                    switch (currChar)
                    {
                        case 'p':
                            newPiece = new Pawn(PieceColors.Black);
                            break;
                        case 'n':
                            newPiece = new Knight(PieceColors.Black);
                            break;
                        case 'b':
                            newPiece = new Bishop(PieceColors.Black);
                            break;
                        case 'r':
                            newPiece = new Rook(PieceColors.Black);
                            break;
                        case 'q':
                            newPiece = new Queen(PieceColors.Black);
                            break;
                        case 'k':
                            newPiece = new King(PieceColors.Black);
                            break;
                        case 'P':
                            newPiece = new Pawn(PieceColors.White);
                            break;
                        case 'N':
                            newPiece = new Knight(PieceColors.White);
                            break;
                        case 'B':
                            newPiece = new Bishop(PieceColors.White);
                            break;
                        case 'R':
                            newPiece = new Rook(PieceColors.White);
                            break;
                        case 'Q':
                            newPiece = new Queen(PieceColors.White);
                            break;
                        case 'K':
                            newPiece = new King(PieceColors.White);
                            break;
                        default:
                            throw new Exception("Invalid Character in FEN");
                    }
                    Squares[i, j].Piece = newPiece;
                }

            }
        }
        return;
    }
}
