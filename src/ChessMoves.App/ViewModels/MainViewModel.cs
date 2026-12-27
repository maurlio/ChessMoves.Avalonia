using ChessMoves.Domain.Board;
using ChessMoves.Domain.Movement;
using ChessMoves.Domain.Pieces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ChessMoves.App.ViewModels;

public partial class MainViewModel(IMoveCalculator moveCalculator) : ViewModelBase
{
    [ObservableProperty]
    private PieceType _selectedPiece = PieceType.Knight;

    [ObservableProperty]
    private PieceColor _selectedColor = PieceColor.White;

    [ObservableProperty]
    private string _status = "Click a square to place the piece";
    private SquareViewModel? _origin;

    public IReadOnlyList<PieceType> PieceTypes { get; } = Enum.GetValues<PieceType>();

    public IReadOnlyList<PieceColor> PieceColors { get; } = Enum.GetValues<PieceColor>();

    public IReadOnlyList<SquareViewModel> Squares { get; } = CreateSquares();

    [RelayCommand]
    private void SelectSquare(SquareViewModel square)
    {
        if (_origin is not null)
        {
            _origin.IsSelected = false;
            _origin.Piece = null;
        }

        _origin = square;
        _origin.IsSelected = true;
        UpdateBoard();
    }

    partial void OnSelectedPieceChanged(PieceType value) => UpdateBoard();

    partial void OnSelectedColorChanged(PieceColor value) => UpdateBoard();

    private void UpdateBoard()
    {
        if (_origin is null)
        {
            return;
        }

        _origin.Piece = SelectedPiece;
        _origin.IsWhitePiece = SelectedColor == PieceColor.White;

        var targets = moveCalculator.GetTargets(SelectedPiece, SelectedColor, _origin.Square);

        foreach (var square in Squares)
        {
            square.IsHighlighted = targets.Contains(square.Square);
        }

        var unit = targets.Count == 1 ? "move" : "moves";
        Status = $"{SelectedColor} {SelectedPiece} on {_origin.Square} · {targets.Count} {unit}";
    }

    private static List<SquareViewModel> CreateSquares()
    {
        var squares = new List<SquareViewModel>(Square.Count);

        for (var rank = Square.BoardSize - 1; rank >= 0; rank--)
        {
            for (var file = 0; file < Square.BoardSize; file++)
            {
                squares.Add(new SquareViewModel(new Square(file, rank)));
            }
        }

        return squares;
    }
}
