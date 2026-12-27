namespace ChessMoves.Domain.Board;

public readonly record struct Square
{
    public const int BoardSize = 8;
    public const int Count = BoardSize * BoardSize;

    public Square(int file, int rank)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(file);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(file, BoardSize);
        ArgumentOutOfRangeException.ThrowIfNegative(rank);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(rank, BoardSize);

        Index = rank * BoardSize + file;
    }

    public int Index { get; }
    public int File => Index % BoardSize;
    public int Rank => Index / BoardSize;
    public static Square FromIndex(int index) => new(index % BoardSize, index / BoardSize);
    public override string ToString() => $"{(char)('a' + File)}{Rank + 1}";
}
