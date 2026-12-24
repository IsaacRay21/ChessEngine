using System.Collections.ObjectModel;
using ChessEngine.Core;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ChessEngine.UI.ViewModels;

public partial class BoardViewModel
{
    public ObservableCollection<SquareViewModel> Board {get; set;} = new();

    public BoardViewModel()
    {
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                Board.Add(new SquareViewModel(i, j));
            }
        }
    } 
}
