using Raylib_cs;

namespace Engine;

/// <summary>
/// Paleta Indexada (4-bit / 0x0-0xF)
/// 
/// ¿Por qué esto es una optimización?
/// 1. Los datos originales (sprites/mapas) solo necesitan 4 bits por pixel
///    en lugar de 32 bits (4 bytes) de RGBA. Reducción de 8x en memoria.
/// 2. Al usar un array estático privado, el acceso es una sola 
///    operación de puntero en memoria (muy rápido).
/// 3. Permite "Palette Swapping" (cambiar todo el look del juego cambiando 16 colores).
/// </summary>
public static class Palette
{
    // Índices de color como constantes (byte ocupa 8 bits, pero solo usamos 4)
    public const byte Black      = 0x0;
    public const byte DarkBlue   = 0x1;
    public const byte DarkPurple = 0x2;
    public const byte DarkGreen  = 0x3;
    public const byte Brown      = 0x4;
    public const byte DarkGray   = 0x5;
    public const byte LightGray  = 0x6;
    public const byte White      = 0x7;
    public const byte Red        = 0x8;
    public const byte Orange     = 0x9;
    public const byte Yellow     = 0xA;
    public const byte Green      = 0xB;
    public const byte Blue       = 0xC;
    public const byte Indigo     = 0xD;
    public const byte Pink       = 0xE;
    public const byte Peach      = 0xF;

    // La Paleta es nuestra "Lookup Table" (LUT) — privada para evitar mutación externa
    private static readonly Color[] _colors = new Color[]
    {
        new Color(0, 0, 0, 255),       // 0x0 Black
        new Color(29, 43, 83, 255),    // 0x1 DarkBlue
        new Color(126, 37, 83, 255),   // 0x2 DarkPurple
        new Color(0, 135, 81, 255),    // 0x3 DarkGreen
        new Color(171, 82, 54, 255),   // 0x4 Brown
        new Color(95, 87, 79, 255),    // 0x5 DarkGray
        new Color(194, 195, 199, 255), // 0x6 LightGray
        new Color(255, 241, 232, 255), // 0x7 White
        new Color(255, 0, 77, 255),    // 0x8 Red
        new Color(255, 163, 0, 255),   // 0x9 Orange
        new Color(255, 236, 39, 255),  // 0xA Yellow
        new Color(0, 228, 54, 255),    // 0xB Green
        new Color(41, 173, 255, 255),  // 0xC Blue
        new Color(131, 118, 156, 255), // 0xD Indigo
        new Color(255, 119, 168, 255), // 0xE Pink
        new Color(255, 204, 170, 255)  // 0xF Peach
    };

    /// <summary>
    /// Obtiene el Color de Raylib usando el índice de 4-bits.
    /// El operador &amp; 0xF asegura que el índice esté siempre entre 0 y 15,
    /// evitando errores de "index out of range".
    /// </summary>
    public static Color Get(int index) => _colors[index & 0xF];

    /// <summary>
    /// Acceso de solo lectura a toda la paleta (para iteración o inspección).
    /// ReadOnlySpan previene la mutación del array desde afuera.
    /// </summary>
    public static ReadOnlySpan<Color> All => _colors;
}
