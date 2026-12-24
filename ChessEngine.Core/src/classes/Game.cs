using System;
using System.Runtime.CompilerServices;

namespace ChessEngine.Core;

public class Game
{
    public const string NewGameFen = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR";
    private Board Board = new Board();
    private bool WhitesTurn = true;
    private bool IsGameOver = false;

    private void NewGame()
    {
        Board.ImportFEN(NewGameFen);
    }
}
