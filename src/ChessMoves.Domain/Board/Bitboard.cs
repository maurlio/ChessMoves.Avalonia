using System.Numerics;

namespace ChessMoves.Domain.Board;

public readonly record struct Bitboard(ulong Value)
{
    public static Bitboard Empty => default;
    public int Count => BitOperations.PopCount(Value);
    public bool IsEmpty => Value == 0;
    public bool Contains(Square square) => (Value & Mask(square)) != 0;
    public Bitboard With(Square square) => new(Value | Mask(square));
    public Enumerator GetEnumerator() => new(Value);
    public static Bitboard operator |(Bitboard left, Bitboard right) => new(left.Value | right.Value);
    private static ulong Mask(Square square) => 1UL << square.Index;

    public struct Enumerator(ulong bits)
    {
        private ulong _remaining = bits;
        public Square Current { get; private set; }

        public bool MoveNext()
        {
            if (_remaining == 0)
            {
                return false;
            }

            Current = Square.FromIndex(BitOperations.TrailingZeroCount(_remaining));
            _remaining &= _remaining - 1;
            return true;
        }
    }
}
