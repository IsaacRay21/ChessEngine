using System.Collections.ObjectModel;
using ChessEngine.Core;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ChessEngine.UI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ObservableCollection<SquareViewModel> Board {get; set; }= new BoardViewModel().Board;
}
