using ChessMoves.Domain.Board;
using ChessMoves.Domain.Pieces;

namespace ChessMoves.Domain.Movement;

internal sealed class SlidingPattern(params Offset[] directions) : IMovementPattern
{
    public Bitboard GetTargets(Square origin, PieceColor color)
    {
        var targets = Bitboard.Empty;

        foreach (var direction in directions)
        {
            var current = origin;

            while (current.TryOffset(direction.File, direction.Rank, out var next))
            {
                targets = targets.With(next);
                current = next;
            }
        }

        return targets;
    }
}
