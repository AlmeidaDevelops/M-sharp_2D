# M# Engine — TODOs

## Fase Alpha (Renderizado + Capas)

### Rendering
- [x] Sistema de sprites 1-bit (bitmask ulong)
- [x] Paleta indexada 4-bit (Palette, 16 colores PICO-8)
- [x] RenderTexture2D con escalado pixel-perfect
- [x] Ventana redimensionable con letterboxing 1:1
- [ ] Sistema de animación "heartbeat" (2 frames por sprite, 2-4 FPS)

### World / Grid
- [x] Tile (readonly struct: sprite + colorIndex)
- [x] TileMap (flat array 16×16, Get/Set/IsValid/Draw)
- [ ] Capa 1 — Interactuables (botones, portales, items)
- [ ] Capa 2 — Entidades/Sólidos (jugador, cajas, muros, enemigos)
- [ ] TileStack — combinar las 3 capas en cada celda

### Core / Lógica
- [ ] Input del jugador (flechas/WASD → dx, dy)
- [ ] TurnProcessor (una acción a la vez, bloquear input hasta resolver)
  - [ ] Sistema de Ticks determinista (reloj fijo del motor, independiente de FPS)
  - [ ] Modo Jugador: ticks avanzan con input humano
  - [ ] Modo IA: ticks avanzan automáticamente, limitados por budget (ej. N ticks por turno)
- [ ] Sistema de colisiones por matriz (consultar Capa 2 antes de mover)
- [ ] Carga de niveles desde archivo (formato por definir)

## Fase Beta (Scripting Lua)
- [ ] Integrar runtime de Lua (MoonSharp o NLua)
- [ ] API: engine.try_move(id, dx, dy)
- [ ] API: engine.get_tile(layer, x, y)
- [ ] API: engine.set_tile(layer, x, y, id)
- [ ] API: engine.find_entity(name)
- [ ] Hooks: on_init(), on_bump(), on_turn(), on_enter()
- [ ] Sistema de carga: un archivo .lua por entidad

## Fase de Pulido
- [ ] Interpolación visual (Lerp) entre celdas
- [ ] Level editor visual (si aplica)
- [ ] Sonido / SFX

## Futuro
- [ ] IA / Bots auto-solvers (A*, Minimax)
- [ ] Competición de IAs (comparar por ticks usados, no por tiempo real)
  - Herramienta de aprendizaje: los usuarios se retan a resolver niveles con código
  - Ranking justo: el tick budget iguala las condiciones sin importar hardware
- [ ] M# 3D (vóxeles / rejilla 3D)
