using ChessMoves.Domain.Board;
using ChessMoves.Domain.Pieces;

namespace ChessMoves.Domain.Movement;

public sealed class MoveCalculator : IMoveCalculator
{
    private static readonly PieceType[] PieceTypes = Enum.GetValues<PieceType>();
    private static readonly PieceColor[] PieceColors = Enum.GetValues<PieceColor>();

    private static readonly Offset[] Orthogonal = [new(1, 0), new(-1, 0), new(0, 1), new(0, -1)];
    private static readonly Offset[] Diagonal = [new(1, 1), new(1, -1), new(-1, 1), new(-1, -1)];

    private static readonly Offset[] KnightJumps =
    [
        new(1, 2), new(2, 1), new(2, -1), new(1, -2),
        new(-1, -2), new(-2, -1), new(-2, 1), new(-1, 2)
    ];

    private readonly Bitboard[] _targets = BuildTable();

    public Bitboard GetTargets(PieceType type, PieceColor color, Square origin) =>
        _targets[IndexOf(type, color, origin)];

    private static int IndexOf(PieceType type, PieceColor color, Square origin) =>
        ((int)type * PieceColors.Length + (int)color) * Square.Count + origin.Index;

    private static Bitboard[] BuildTable()
    {
        var table = new Bitboard[PieceTypes.Length * PieceColors.Length * Square.Count];

        foreach (var type in PieceTypes)
        {
            var pattern = CreatePattern(type);

            foreach (var color in PieceColors)
            {
                for (var index = 0; index < Square.Count; index++)
                {
                    var origin = Square.FromIndex(index);
                    table[IndexOf(type, color, origin)] = pattern.GetTargets(origin, color);
                }
            }
        }

        return table;
    }

    private static IMovementPattern CreatePattern(PieceType type) => type switch
    {
        PieceType.Pawn => new PawnPattern(),
        PieceType.Knight => new SteppingPattern(KnightJumps),
        PieceType.Bishop => new SlidingPattern(Diagonal),
        PieceType.Rook => new SlidingPattern(Orthogonal),
        PieceType.Queen => new SlidingPattern([.. Orthogonal, .. Diagonal]),
        PieceType.King => new SteppingPattern([.. Orthogonal, .. Diagonal]),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
    };
}
