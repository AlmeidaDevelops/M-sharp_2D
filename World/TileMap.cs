namespace Engine;

/// <summary>
/// Representa una capa de la matriz 16×16.
/// Almacena tiles en un array flat para acceso rápido O(1).
/// 
/// Navegación en el flat array:
///   index = cellY * 16 + cellX
///   Arriba:    index - 16  (dy = -1)
///   Abajo:     index + 16  (dy = +1)
///   Izquierda: index - 1   (dx = -1)
///   Derecha:   index + 1   (dx = +1)
/// </summary>
public class TileMap
{
    public const int Width = 16;
    public const int Height = 16;
    public const int TotalCells = Width * Height; // 256

    // Array flat: más rápido que arrays multidimensionales en C#
    private readonly Tile[] _tiles = new Tile[TotalCells];

    /// <summary>
    /// Verifica si una coordenada de celda está dentro de los límites del mapa.
    /// </summary>
    public static bool IsValid(int cellX, int cellY) =>
        cellX >= 0 && cellX < Width && cellY >= 0 && cellY < Height;

    /// <summary>
    /// Obtiene el tile en la posición (cellX, cellY).
    /// Retorna un Tile vacío si la posición está fuera de límites.
    /// </summary>
    public Tile Get(int cellX, int cellY)
    {
        if (!IsValid(cellX, cellY)) return default;
        return _tiles[cellY * Width + cellX];
    }

    /// <summary>
    /// Coloca un tile en la posición (cellX, cellY).
    /// No hace nada si la posición está fuera de límites.
    /// </summary>
    public void Set(int cellX, int cellY, Tile tile)
    {
        if (!IsValid(cellX, cellY)) return;
        _tiles[cellY * Width + cellX] = tile;
    }

    /// <summary>
    /// Dibuja todos los tiles no vacíos de esta capa.
    /// </summary>
    public void Draw()
    {
        for (int cellY = 0; cellY < Height; cellY++)
        {
            for (int cellX = 0; cellX < Width; cellX++)
            {
                Tile tile = _tiles[cellY * Width + cellX];

                if (!tile.IsEmpty)
                {
                    Sprite.Draw(tile.Sprite, (byte)cellX, (byte)cellY, tile.ColorIndex);
                }
            }
        }
    }
}
