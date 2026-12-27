using ChessMoves.Domain.Pieces;

namespace ChessMoves.App.ViewModels;

internal static class PieceSymbols
{
    public static string Get(PieceType type, PieceColor color)
    {
        var isWhite = color == PieceColor.White;

        return type switch
        {
            PieceType.King => isWhite ? "♔" : "♚",
            PieceType.Queen => isWhite ? "♕" : "♛",
            PieceType.Rook => isWhite ? "♖" : "♜",
            PieceType.Bishop => isWhite ? "♗" : "♝",
            PieceType.Knight => isWhite ? "♘" : "♞",
            PieceType.Pawn => isWhite ? "♙" : "♟\uFE0E",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }
}
