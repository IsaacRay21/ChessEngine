namespace ChessEngine.Core;

public class Square
{
    public bool Occupied;
    public Piece? Piece;

    public Square()
    {
        Occupied = false;
        Piece = null;
    }
}