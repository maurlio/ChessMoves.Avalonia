using ChessMoves.Domain.Board;
using ChessMoves.Domain.Pieces;

namespace ChessMoves.Domain.Movement;

public interface IMoveCalculator
{
    Bitboard GetTargets(PieceType type, PieceColor color, Square origin);
}
