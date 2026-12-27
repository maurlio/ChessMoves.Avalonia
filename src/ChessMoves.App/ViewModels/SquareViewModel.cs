using ChessMoves.Domain.Board;
using ChessMoves.Domain.Pieces;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ChessMoves.App.ViewModels;

public partial class SquareViewModel(Square square) : ViewModelBase
{
    [ObservableProperty]
    private PieceType? _piece;

    [ObservableProperty]
    private bool _isWhitePiece;

    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    private bool _isHighlighted;

    public Square Square { get; } = square;

    public bool IsDark => (Square.File + Square.Rank) % 2 == 0;
}
