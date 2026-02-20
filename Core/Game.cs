using Raylib_cs;

namespace Engine;

/// <summary>
/// Clase principal del motor. Controla el ciclo de vida del juego:
/// Init → Update → Draw → Shutdown.
/// 
/// Renderiza todo a un canvas virtual de 128x128 (RenderTexture2D)
/// y lo escala a la ventana real manteniendo píxeles nítidos.
/// </summary>
public static class Game
{
    // Resolución lógica del motor (128x128 = grid de 16x16 celdas de 8x8)
    public const int VirtualWidth = 128;
    public const int VirtualHeight = 128;

    // Factor de escala para la ventana real
    private const int Scale = 4;

    // Canvas virtual donde se dibuja todo a resolución nativa
    private static RenderTexture2D _canvas;

    // Capa 0: Suelo (decorativo, estático)
    private static TileMap _ground = new TileMap();

    /// <summary>
    /// Inicializa la ventana y crea el canvas virtual.
    /// </summary>
    public static void Init()
    {
        // Permitir que la ventana sea redimensionable
        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
        Raylib.InitWindow(VirtualWidth * Scale, VirtualHeight * Scale, "M# 2D");
        
        // Crear el canvas virtual a resolución lógica
        _canvas = Raylib.LoadRenderTexture(VirtualWidth, VirtualHeight);
        
        // Filtro de punto: mantiene los píxeles nítidos al escalar (sin blur)
        Raylib.SetTextureFilter(_canvas.Texture, TextureFilter.Point);

        // === Cargar nivel demo en la Capa 0 ===
        LoadDemoLevel();
    }

    /// <summary>
    /// Carga un nivel de demostración en la Capa 0.
    /// En el futuro esto se reemplazará por carga desde archivos.
    /// </summary>
    private static void LoadDemoLevel()
    {
        // Los sprites que ya teníamos como demo
        ulong arrowSprite  = 0xFFC0A09088848281;
        ulong smileSprite  = 0x24242481423C00;
        ulong pieSprite    = 0xC0A0909F981423C;
        ulong personSprite = 0x19197FFEBCBC2424;

        // Llenar bloques de 4x4 en cada esquina del grid
        for (byte i = 0; i < 16; i++)
        {
            byte gx = (byte)(i % 4);
            byte gy = (byte)(i / 4);

            _ground.Set(gx, gy, new Tile(arrowSprite, i));
            _ground.Set(gx + 4, gy + 4, new Tile(smileSprite, i));
            _ground.Set(gx + 8, gy + 8, new Tile(pieSprite, i));
            _ground.Set(gx + 12, gy + 12, new Tile(personSprite, i));
        }
    }

    /// <summary>
    /// Lógica del juego por frame (turnos, input, IA).
    /// Por ahora vacío — preparado para el TurnProcessor.
    /// </summary>
    public static void Update()
    {
        // TODO: Procesar input del jugador
        // TODO: TurnProcessor — ejecutar turnos
    }

    /// <summary>
    /// Renderiza el frame:
    /// 1. Dibuja todo al canvas virtual (128x128)
    /// 2. Escala el canvas a la ventana real
    /// </summary>
    public static void Draw()
    {
        // === Paso 1: Dibujar al canvas virtual ===
        Raylib.BeginTextureMode(_canvas);
        Raylib.ClearBackground(Raylib_cs.Color.Black);

        // Renderizar Capa 0 (Suelo)
        _ground.Draw();

        Raylib.EndTextureMode();

        // === Paso 2: Escalar canvas a la ventana real ===
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Raylib_cs.Color.Black); // Esto pintará las barras negras

        // Calcular el tamaño actual de la ventana
        float screenWidth = Raylib.GetScreenWidth();
        float screenHeight = Raylib.GetScreenHeight();

        // Calcular el factor de escala para mantener la relación de aspecto 1:1 (el menor entre ancho y alto)
        float scale = System.Math.Min(screenWidth / VirtualWidth, screenHeight / VirtualHeight);

        // Calcular la posición para centrar el canvas (crear el letterboxing o padding)
        float offsetX = (screenWidth - (VirtualWidth * scale)) / 2f;
        float offsetY = (screenHeight - (VirtualHeight * scale)) / 2f;

        // La textura de RenderTexture tiene el eje Y invertido en OpenGL,
        // por eso usamos altura negativa en el source rectangle.
        Rectangle source = new Rectangle(0, 0, VirtualWidth, -VirtualHeight);
        
        // El rectángulo de destino usa nuestro scale y offsets calculados
        Rectangle dest = new Rectangle(offsetX, offsetY, VirtualWidth * scale, VirtualHeight * scale);

        Raylib.DrawTexturePro(_canvas.Texture, source, dest, System.Numerics.Vector2.Zero, 0f, Raylib_cs.Color.White);

        Raylib.EndDrawing();
    }

    /// <summary>
    /// Libera recursos y cierra la ventana.
    /// </summary>
    public static void Shutdown()
    {
        Raylib.UnloadRenderTexture(_canvas);
        Raylib.CloseWindow();
    }
}
