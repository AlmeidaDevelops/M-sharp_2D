Documentación Técnica: Proyecto M# (Matrix Sharp)
1. Introducción
M# es un motor de videojuegos 2D (con visión a futuro 3D) desarrollado en C# utilizando la librería Raylib-cs. Está diseñado bajo una filosofía minimalista y "data-driven", optimizado para juegos de puzles por turnos y lógica de celdas, inspirado en herramientas como PICO-8 y PuzzleScript pero con la potencia de un lenguaje moderno y scripting en Lua.

2. Especificaciones de Pantalla y Resolución
Para garantizar una estética retro consistente y facilitar la lógica matemática, el motor utiliza una resolución virtual fija escalable:

Resolución Lógica: 128 x 128 píxeles.

Tamaño de Celda (Tile): 8 x 8 píxeles.

Matriz Principal (Grid): 16 x 16 celdas.

Ratio de Aspecto: 1:1 (Cuadrado), ideal para puzles simétricos.

Escalado: Se utiliza una RenderTexture2D de Raylib con filtro de punto (TEXTURE_FILTER_POINT) para permitir el reescalado a ventanas modernas (ej. 512x512 o 1024x1024) sin pérdida de nitidez.

3. Gráficos y Sprites (Sistema 1-Bit)
El motor utiliza un sistema de almacenamiento binario para maximizar la eficiencia y facilitar el scripting:

Representación: Cada sprite de 8x8 se almacena como una matriz binaria o un tipo ulong (64 bits), donde cada bit representa un píxel (1 = color, 0 = transparente/fondo).

Colorización: Los sprites funcionan como máscaras. El color se aplica en tiempo de renderizado mediante el parámetro de tinte de Raylib.

Animación: Sistema de "latido" (heartbeat) por defecto con 2 estados (frames) por entidad, procesados a una tasa de 2 a 4 FPS para dar vida al entorno sin distraer de la lógica.

4. Arquitectura de Capas (TileStack)
Para evitar la pérdida de datos al mover entidades y permitir decoraciones, cada celda de la matriz de 16x16 se compone de tres capas obligatorias:

Capa 0 - Suelo: Información puramente decorativa y estática (pasto, baldosas).

Capa 1 - Interactuables: Objetos funcionales que no bloquean el paso pero disparan eventos (botones, portales, puntos/items).

Capa 2 - Entidades/Sólidos: Objetos que ocupan espacio físico y tienen comportamientos complejos (jugador, cajas, muros, enemigos).

5. Arquitectura de Datos y Entidades
M# utiliza un enfoque Data-Driven (orientado a datos) para facilitar la extensibilidad y el modding:

Un Archivo por Entidad: Cada tipo de objeto se define en un archivo .lua independiente que contiene sus datos (sprite, color, propiedades) y su lógica.

Contrato de Entidad (Hooks): El motor se comunica con los scripts de Lua a través de funciones predefinidas:

on_init(): Inicialización de variables.

on_bump(source, dx, dy): Se activa cuando otra entidad intenta ocupar su celda. Determina si es sólida o si se mueve (lógica de empuje).

on_turn(): Ejecuta la lógica después de cada acción del jugador (IA, trampas).

on_enter(): Se dispara cuando una entidad entra en una celda de la Capa 1.

6. Sistema de Movimiento y Colisiones
La lógica de colisiones es puramente matemática y basada en la matriz, no en físicas de colisión de rectángulos:

Validación Previa: Antes de mover una entidad, el motor consulta la Capa 2 de la celda de destino y ejecuta el hook on_bump.

Autoridad del Mapa: La matriz es la "fuente de la verdad". Las entidades no se comunican directamente, sino que el motor actúa como mediador.

Movimiento por Turnos: El TurnProcessor garantiza que solo se procese una acción a la vez, bloqueando el input hasta que la lógica de la matriz se haya actualizado.

7. Integración de Scripting (M# API)
El motor expone una API a Lua para que el usuario pueda manipular el mundo sin tocar el código fuente en C#:

engine.try_move(id, dx, dy): Intenta desplazar una entidad.

engine.get_tile(layer, x, y): Consulta qué hay en una posición específica.

engine.set_tile(layer, x, y, id): Modifica el mapa en tiempo real.

engine.find_entity(name): Localiza entidades para lógica de IA o persecución.

8. IA y Automatización (Bots & Speedrunning)
Dado que M# funciona con una matriz determinista, movimiento por turnos exacto y los scripts están aislados, el motor es el entorno perfecto para practicar Inteligencia Artificial en videojuegos:

Scripts para Enemigos/NPCs: Los usuarios pueden escribir scripts en Lua para que entidades resuelvan puzles o persigan al jugador.

Bots y Auto-Solvers: La API permite crear scripts externos u observar los estados de la matriz para crear IAs que resuelvan el nivel o hagan speedrunning de forma automatizada (ej. usando A*, Minimax o algoritmos de búsqueda).

Entorno Determinista: Al no depender de físicas continuas ni de deltatime variable, las IAs pueden simular los turnos mentalmente asegurando resultados 100% predecibles y reproducibles.

9. Hoja de Ruta (Roadmap)
Fase Alpha: Implementación del renderizador de matrices de 8x8 y el sistema de 3 capas en C#.

Fase Beta: Integración de Lua y el sistema de carga de archivos individuales por entidad.

Fase de Pulido: Añadir interpolación visual (Lerp) para suavizar el movimiento entre celdas.

Futuro (M# 3D): Transición de la matriz 2D a una estructura de vóxeles o rejilla 3D manteniendo la misma lógica de scripting.