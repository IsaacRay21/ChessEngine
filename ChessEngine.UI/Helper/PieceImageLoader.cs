
using System;
using System.Collections.Generic;
using System.Net;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ChessEngine.Core;

public static class PieceImageLoader
{
    public static Dictionary<string, Bitmap> Cache = new ()
    {
        ["w-pawn"] = Load("w-pawn.png"),
        ["w-knight"] = Load("w-knight.png"),
        ["w-bishop"] = Load("w-bishop.png"),
        ["w-rook"] = Load("w-rook.png"),
        ["w-queen"] = Load("w-queen.png"),
        ["w-king"] = Load("w-king.png"),
        ["b-pawn"] = Load("b-pawn.png"),
        ["b-knight"] = Load("b-knight.png"),
        ["b-bishop"] = Load("b-bishop.png"),
        ["b-rook"] = Load("b-rook.png"),
        ["b-queen"] = Load("b-queen.png"),
        ["b-king"] = Load("b-king.png"),

    };

    public static Bitmap Load(string filename)
    {
        return new Bitmap(AssetLoader.Open(new Uri($"avares://ChessEngine.UI/Assets/pieces/{filename}")));
    }

    public static Bitmap Get(string piece)
    {
        return Cache[piece];
    }
}