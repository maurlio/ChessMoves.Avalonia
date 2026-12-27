using ChessMoves.Domain.Board;
using ChessMoves.Domain.Pieces;

namespace ChessMoves.Domain.Movement;

internal sealed class PawnPattern : IMovementPattern
{
    public Bitboard GetTargets(Square origin, PieceColor color)
    {
        var (step, startRank) = color == PieceColor.White ? (1, 1) : (-1, Square.BoardSize - 2);
        var targets = Bitboard.Empty;

        if (!origin.TryOffset(0, step, out var singleStep))
        {
            return targets;
        }

        targets = targets.With(singleStep);

        if (origin.Rank == startRank && origin.TryOffset(0, 2 * step, out var doubleStep))
        {
            targets = targets.With(doubleStep);
        }

        return targets;
    }
}
