using ChessMoves.Domain.Board;
using ChessMoves.Domain.Pieces;

namespace ChessMoves.Domain.Movement;

internal sealed class SteppingPattern(params Offset[] offsets) : IMovementPattern
{
    public Bitboard GetTargets(Square origin, PieceColor color)
    {
        var targets = Bitboard.Empty;

        foreach (var offset in offsets)
        {
            if (origin.TryOffset(offset.File, offset.Rank, out var target))
            {
                targets = targets.With(target);
            }
        }

        return targets;
    }
}
