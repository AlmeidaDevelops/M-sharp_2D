using Raylib_cs;

namespace Engine;

/**
 * REFACTOR: Sprites Monocromáticos de 1-bit
 * 
 * Micro-optimización extrema:
 * - Un sprite de 8x8 pixeles normalmente ocupa 256 bytes (64 pixeles * 4 bytes RGBA).
 * - Con esta técnica, ¡todo el sprite cabe en 8 bytes (un solo ulong)!
 * - Reducción de memoria: 32x.
 */
public static class Sprite
{
    /// <summary>
    /// Dibuja un sprite de 8x8 pixeles usando un bitmask de 64 bits.
    /// </summary>
    /// <param name="data">Bitmask (cada bit es un pixel: 1=encendido, 0=apagado)</param>
    /// <param name="cellX">Coordenada X de la celda en la matriz 16x16 (0 a 15)</param>
    /// <param name="cellY">Coordenada Y de la celda en la matriz 16x16 (0 a 15)</param>
    /// <param name="colorIndex">Índice de 4-bits de nuestra paleta</param>
    public static void Draw(ulong data, byte cellX, byte cellY, byte colorIndex)
    {
        // Obtenemos el color real una sola vez
        Color color = Palette.Get(colorIndex);

        for (int py = 0; py < 8; py++)
        {
            for (int px = 0; px < 8; px++)
            {
                // Calculamos la posición del bit:
                // Empezamos por el bit más significativo (63) para el pixel (0,0)
                int bitPos = (7 - py) * 8 + (7 - px);
                
                // Extraemos el bit usando desplazamiento y AND
                bool isSet = ((data >> bitPos) & 1) == 1;

                if (isSet)
                {
                    Raylib.DrawPixel(cellX * 8 + px, cellY * 8 + py, color);
                }
            }
        }
    }
}
