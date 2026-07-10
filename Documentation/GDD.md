# GDD — Dark Fantasy FPS RPG (título provisional: *Luna Carmesí*)

> Documento vivo. Los números de este documento son la fuente de verdad
> y coinciden con los valores por defecto de los scripts en `UnityDropIn/Scripts/`.

## High Concept

Un RPG de acción en primera persona de fantasía oscura: exploras un mundo
opresivo iluminado solo por luces diegéticas, combates cuerpo a cuerpo en
duelos de espaciado estilo soulslike, y progresas recuperando **esencia**
de tus víctimas — que pierdes al morir.

**Fórmula corta:** King's Field modernizado + el peso del combate de Lies of P
+ la dirección de arte "anime realista oscuro" de Code Vein/Stellar Blade.

## Pilares de diseño (3, no negociables)

1. **Opresión atmosférica** — la oscuridad es la mecánica de terror. La luz
   guía, revela y miente. Nunca hay "luz de relleno": si algo brilla, significa algo.
2. **Combate de espaciado** — cada golpe cuesta estamina, cada enemigo
   telegrafía sus ataques. Ganas leyendo y posicionándote, no machacando el click.
3. **Riesgo con memoria** — la esencia se suelta donde mueres. El mapa
   recuerda tus errores y te obliga a volver por ellos.

## Core Loop

```
Explorar (tensión) → Encontrar enemigo → Duelo de espaciado
   → Ganar esencia → ¿Seguir arriesgando o volver al santuario?
      → Descansar: curas y subes daño... pero el mundo se rearma
         → Explorar más profundo
```

El loop secundario (muerte): morir → soltar esencia → respawn en santuario
→ correr de vuelta → recuperarla (o perderla para siempre si mueres de nuevo).

## Mecánicas — Fase 1 (valores actuales)

### Jugador
| Atributo | Valor |
|---|---|
| Vida | 100 (no regenera; solo cura el santuario) |
| Estamina | 100 — sprint drena 14/s, regenera 26/s tras 0.9 s de pausa |
| Exhausto | al llegar a 0 sprintando: no puedes sprintar hasta recuperar 30% |
| Velocidad | caminar 4 m/s · sprint 6.5 m/s |
| Salto | 1.1 m con coyote time de 0.15 s |

### Ataque melee
| Fase | Duración |
|---|---|
| Anticipación (windup) | 0.32 s |
| Golpe | instantáneo (esfera de radio 1 m a 2.3 m) |
| Recuperación | 0.45 s |

Costo: 22 de estamina (≈4 ataques seguidos y quedas seco).
Al conectar: hitstop de 0.06 s + kick de cámara. Daño = 20 + 6×(nivel−1).

### Enemigos
| | Acechador | Bruto |
|---|---|---|
| Vida | 60 (3 golpes al inicio) | 150 |
| Daño | 25 (4 golpes te matan) | 40 |
| Windup del ataque | 0.55 s | 0.75 s |
| Velocidad persecución | 3.6 m/s | 3.0 m/s |
| Stagger al recibir daño | Sí (0.35 s) | **No** — no lo interrumpes |
| Esencia | 2 | 6 |
| Detección | vista 11 m / cono 110° / oído 2.5 m | igual |

**Regla de oro del combate:** el jugador camina hacia atrás a 4 m/s y el windup
enemigo dura 0.55 s → retroceder a tiempo SIEMPRE esquiva. Morir es culpa tuya.

### Progresión
- 1 stat en Fase 1: **Daño**. Subir nivel cuesta `4 + 3×(nivel−1)` esencia.
- Se sube solo en el santuario (tecla F).

### Santuario (la "hoguera")
- Descansar (E): cura todo, fija respawn, **revive a todos los enemigos**.
- Mejorar (F): gasta esencia → +6 de daño.

### Muerte
- Sueltas TODA la esencia en una esfera carmesí donde caíste.
- Respawn en el último santuario tras 3.5 s. Enemigos reviven.
- Si mueres llevando esencia nueva, la mancha anterior desaparece.

## Controles
| Acción | Tecla |
|---|---|
| Mover | WASD |
| Sprint | Shift izq. |
| Saltar | Espacio |
| Atacar | Click izquierdo |
| Interactuar / Mejorar | E / F |

## Alcance de la Fase 1 (y NADA más)

✅ Todo lo de arriba, en cubos grises.
❌ Sin: bloqueo, dodge roll, armas múltiples, hechizos, inventario, diálogo,
sonido, tercera persona. Cada uno de esos se gana su lugar DESPUÉS de que
el loop básico demuestre ser tenso y satisfactorio.

**Criterio de validación (la única pregunta que importa):**
> ¿Recorrer el dungeon gris genera tensión, y matar al Bruto se siente ganado?

Si la respuesta es no, se ajustan números y layout — no se añade contenido.
