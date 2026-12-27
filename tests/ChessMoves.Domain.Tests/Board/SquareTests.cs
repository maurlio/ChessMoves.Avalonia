using ChessMoves.Domain.Board;

namespace ChessMoves.Domain.Tests.Board;

public class SquareTests
{
    [Theory]
    [InlineData(0, 0, 0, "a1")]
    [InlineData(7, 0, 7, "h1")]
    [InlineData(4, 3, 28, "e4")]
    [InlineData(7, 7, 63, "h8")]
    public void Constructor_MapsCoordinatesToIndexAndName(int file, int rank, int index, string name)
    {
        var square = new Square(file, rank);

        Assert.Equal(index, square.Index);
        Assert.Equal(name, square.ToString());
        Assert.Equal(square, Square.FromIndex(index));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(8, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 8)]
    public void Constructor_RejectsCoordinatesOutsideBoard(int file, int rank)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Square(file, rank));
    }
}
