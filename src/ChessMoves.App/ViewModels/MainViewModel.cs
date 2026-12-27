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
            _origin.Symbol = string.Empty;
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

        _origin.Symbol = PieceSymbols.Get(SelectedPiece, SelectedColor);
        var targets = moveCalculator.GetTargets(SelectedPiece, SelectedColor, _origin.Square);

        foreach (var square in Squares)
        {
            square.IsHighlighted = targets.Contains(square.Square);
        }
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
