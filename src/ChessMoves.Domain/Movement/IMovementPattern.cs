using ChessMoves.Domain.Board;
using ChessMoves.Domain.Pieces;

namespace ChessMoves.Domain.Movement;

internal interface IMovementPattern
{
    Bitboard GetTargets(Square origin, PieceColor color);
}
