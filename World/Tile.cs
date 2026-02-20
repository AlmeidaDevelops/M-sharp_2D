namespace Engine;

/// <summary>
/// Representa un tile individual en la matriz.
/// Inmutable (readonly struct) para optimización del compilador.
/// Tamaño: 9 bytes (8 ulong + 1 byte).
/// </summary>
public readonly struct Tile
{
    /// <summary>Bitmask de 64 bits que define el sprite 8x8 (1=pixel, 0=vacío).</summary>
    public readonly ulong Sprite;

    /// <summary>Índice de 4-bits en la Palette (0x0 a 0xF).</summary>
    public readonly byte ColorIndex;

    /// <summary>Un tile vacío no tiene sprite (nada que dibujar).</summary>
    public bool IsEmpty => Sprite == 0;

    public Tile(ulong sprite, byte colorIndex)
    {
        Sprite = sprite;
        ColorIndex = colorIndex;
    }
}
