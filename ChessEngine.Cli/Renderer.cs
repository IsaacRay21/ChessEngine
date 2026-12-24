using System.Net;
using System.Threading.Channels;

public class Renderer
{
    public Renderer(){}
    public static string renderBoard(string FEN)
    {
        string[] ranks = FEN.Split("/");

        string board = "";
        
        for (int i = 0; i < 8; i++)
        {
            board += " - - - - - - - - \n";
            board += '|';
            for (int j = 0; j< 8; j++)
            {
                if (char.IsNumber(ranks[i][j]))
                {
                    int emptySquares = ranks[i][j] - '0';
                    board += string.Concat(Enumerable.Repeat(" |", emptySquares));                    j += emptySquares;
                }
                else
                {
                    board += pieceIcons[ranks[i][j]];
                }
                if (j >= 8)
                {
                    break;
                } 
                board += '|';
            }
            board += '\n';
        }

        board += " - - - - - - - - \n";
        return board;
    }

    public static Dictionary<char, char> pieceIcons = new ()
    {
        ['p'] = '♟',
        ['n'] = '♞',
        ['b'] = '♝',
        ['r'] = '♜',
        ['q'] = '♛',
        ['k'] = '♚',
        ['P'] = '♙',
        ['N'] = '♘',
        ['B'] = '♗',
        ['R'] = '♖',
        ['Q'] = '♕',
        ['K'] = '♔'
    };
}