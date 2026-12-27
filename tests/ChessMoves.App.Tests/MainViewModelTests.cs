using ChessMoves.App.ViewModels;
using ChessMoves.Domain.Movement;
using ChessMoves.Domain.Pieces;

namespace ChessMoves.App.Tests;

public class MainViewModelTests
{
    private readonly MainViewModel _viewModel = new(new MoveCalculator());

    [Fact]
    public void SelectSquare_PlacesPieceAndHighlightsTargets()
    {
        Select("b1");

        Assert.Equal(PieceType.Knight, Find("b1").Piece);
        Assert.Equal(["a3", "c3", "d2"], HighlightedSquares());
    }

    [Fact]
    public void SelectSquare_ClearsPreviousSelection()
    {
        Select("b1");
        Select("h8");

        Assert.Null(Find("b1").Piece);
        Assert.False(Find("b1").IsSelected);
        Assert.Equal(["f7", "g6"], HighlightedSquares());
    }

    [Fact]
    public void ChangingPiece_RefreshesBoard()
    {
        Select("a1");

        _viewModel.SelectedPiece = PieceType.Rook;

        Assert.Equal(PieceType.Rook, Find("a1").Piece);
        Assert.Equal(14, HighlightedSquares().Count);
    }

    [Fact]
    public void ChangingColor_ReversesPawnDirection()
    {
        _viewModel.SelectedPiece = PieceType.Pawn;
        Select("e2");

        _viewModel.SelectedColor = PieceColor.Black;

        Assert.Equal(["e1"], HighlightedSquares());
    }

    private void Select(string name) => _viewModel.SelectSquareCommand.Execute(Find(name));

    private SquareViewModel Find(string name) =>
        _viewModel.Squares.Single(square => square.Square.ToString() == name);

    private List<string> HighlightedSquares() =>
        _viewModel.Squares
            .Where(square => square.IsHighlighted)
            .Select(square => square.Square.ToString())
            .Order()
            .ToList();
}
