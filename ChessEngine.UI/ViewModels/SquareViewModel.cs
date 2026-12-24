using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ChessEngine.Core;
using Avalonia.Media.Imaging;
using System.Dynamic;

namespace ChessEngine.UI.ViewModels;

public partial class SquareViewModel :ViewModelBase
{
    public int Rank;
    public int File;
    public bool isDark;

    [ObservableProperty]
    public partial Bitmap? pieceImagePath {get; set;}

    [ObservableProperty]
    public partial string squareColor {get; set; } = "";

    

    public SquareViewModel(int rank, int file)
    {
        Rank = rank;
        File = file;
        isDark = (Rank + File) % 2 != 0;
        squareColor = isDark ? "DarkGreen" : "White";
    }

    public void setPiece(string piece)
    {
        pieceImagePath = PieceImageLoader.Get(piece);
    }
}
