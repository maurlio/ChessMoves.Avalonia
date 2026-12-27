using ChessMoves.Domain.Board;
using ChessMoves.Domain.Movement;
using ChessMoves.Domain.Pieces;

namespace ChessMoves.Domain.Tests.Movement;

public class MoveCalculatorTests
{
    private readonly MoveCalculator _calculator = new();

    [Theory]
    [InlineData(PieceType.Knight, "a1", 2)]
    [InlineData(PieceType.Knight, "e4", 8)]
    [InlineData(PieceType.King, "a1", 3)]
    [InlineData(PieceType.King, "e4", 8)]
    [InlineData(PieceType.Rook, "e4", 14)]
    [InlineData(PieceType.Bishop, "a1", 7)]
    [InlineData(PieceType.Bishop, "e4", 13)]
    [InlineData(PieceType.Queen, "a1", 21)]
    [InlineData(PieceType.Queen, "e4", 27)]
    public void GetTargets_ReturnsExpectedCount(PieceType type, string origin, int expected)
    {
        var targets = _calculator.GetTargets(type, PieceColor.White, Parse(origin));

        Assert.Equal(expected, targets.Count);
    }

    [Theory]
    [InlineData(PieceColor.White, "e2", "e3 e4")]
    [InlineData(PieceColor.White, "e4", "e5")]
    [InlineData(PieceColor.White, "e8", "")]
    [InlineData(PieceColor.Black, "e7", "e5 e6")]
    [InlineData(PieceColor.Black, "e1", "")]
    public void GetTargets_MovesPawnAccordingToColor(PieceColor color, string origin, string expected)
    {
        var targets = _calculator.GetTargets(PieceType.Pawn, color, Parse(origin));

        Assert.Equal(expected, Format(targets));
    }

    [Fact]
    public void GetTargets_DoesNotWrapKnightAroundBoardEdges()
    {
        var targets = _calculator.GetTargets(PieceType.Knight, PieceColor.White, Parse("h4"));

        Assert.Equal("g2 f3 f5 g6", Format(targets));
    }

    private static Square Parse(string name) => new(name[0] - 'a', name[1] - '1');

    private static string Format(Bitboard bitboard)
    {
        var names = new List<string>();

        foreach (var square in bitboard)
        {
            names.Add(square.ToString());
        }

        return string.Join(' ', names);
    }
}
