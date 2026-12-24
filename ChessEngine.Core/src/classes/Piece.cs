using System.Runtime.CompilerServices;

namespace ChessEngine.Core;

public abstract class Piece(PieceColors color)
{
    public PieceColors Color { get; } = color;

    public abstract void Move();
}

public class Pawn(PieceColors color) : Piece(color)
{
    public override void Move() { }
}

public class Knight(PieceColors color) : Piece(color)
{
    public override void Move() { }
}
public class Bishop(PieceColors color) : Piece(color)
{
    public override void Move() { }
}
public class Rook(PieceColors color) : Piece(color)
{
    public override void Move() { }
}
public class Queen(PieceColors color) : Piece(color)
{
    public override void Move() { }
}public class King(PieceColors color) : Piece(color)
{
    public override void Move() { }
}
