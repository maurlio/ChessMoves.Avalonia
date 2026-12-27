using ChessMoves.Domain.Board;

namespace ChessMoves.Domain.Tests.Board;

public class BitboardTests
{
    [Fact]
    public void With_AddsSquareWithoutChangingOriginal()
    {
        var square = new Square(4, 3);

        var result = Bitboard.Empty.With(square);

        Assert.True(result.Contains(square));
        Assert.Equal(1, result.Count);
        Assert.True(Bitboard.Empty.IsEmpty);
    }

    [Fact]
    public void Enumeration_YieldsSquaresInIndexOrder()
    {
        var bitboard = Bitboard.Empty
            .With(new Square(7, 7))
            .With(new Square(0, 0));

        var names = new List<string>();

        foreach (var square in bitboard)
        {
            names.Add(square.ToString());
        }

        Assert.Equal(["a1", "h8"], names);
    }
}
