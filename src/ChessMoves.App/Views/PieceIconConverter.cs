using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using ChessMoves.Domain.Pieces;

namespace ChessMoves.App.Views;

public sealed class PieceIconConverter : IValueConverter
{
    public static readonly PieceIconConverter Instance = new();

    private const string Base = " M22,80 H78 V90 H22 Z";

    private readonly Dictionary<PieceType, Geometry> _cache = [];

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not PieceType type)
        {
            return null;
        }

        if (!_cache.TryGetValue(type, out var icon))
        {
            icon = Geometry.Parse("F1 " + GetOutline(type) + Base);
            _cache[type] = icon;
        }

        return icon;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();

    private static string GetOutline(PieceType type) => type switch
    {
        PieceType.Pawn => "M50,15 A13,13 0 1 1 49.9,15 Z M40,42 H60 C60,58 68,68 72,80 H28 C32,68 40,58 40,42 Z",
        PieceType.Knight => "M32,80 C32,64 42,58 49,48 L33,55 L24,46 L42,28 L45,13 L55,23 C72,28 78,48 71,80 Z M46,33 A2.5,2.5 0 1 1 45.9,33 Z",
        PieceType.Bishop => "M50,8 A6,6 0 1 1 49.9,8 Z M50,21 C66,32 70,46 61,58 H39 C30,46 34,32 50,21 Z M55,33 L46,45 M41,58 H59 C60,68 65,74 70,80 H30 C35,74 40,68 41,58 Z",
        PieceType.Rook => "M27,18 H38 V27 H45 V18 H55 V27 H62 V18 H73 V40 H64 L68,80 H32 L36,40 H27 Z",
        PieceType.Queen => "M22,22 A5,5 0 1 1 21.9,22 Z M37,13 A5,5 0 1 1 36.9,13 Z M63,13 A5,5 0 1 1 62.9,13 Z M78,22 A5,5 0 1 1 77.9,22 Z M23,32 L37,50 L37,23 L50,48 L63,23 L63,50 L77,32 L68,68 H32 Z M32,68 H68 L72,80 H28 Z",
        PieceType.King => "M46,7 H54 V15 H62 V23 H54 V33 H46 V23 H38 V15 H46 Z M50,33 C55,43 62,38 70,40 C84,45 78,59 66,68 H34 C22,59 16,45 30,40 C38,38 45,43 50,33 Z M34,68 H66 L72,80 H28 Z",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
    };
}
