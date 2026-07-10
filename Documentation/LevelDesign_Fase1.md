# Diseño de Nivel — Dungeon Gris (Fase 1)

El nivel vive como mapa ASCII dentro de
`Scripts/Editor/GreyboxGenerator.cs`. Editar el mapa + regenerar = iterar
el layout en segundos. Celda = 2 m, muros de 3.6 m.

## El mapa

```
##########################
#......###################      Sala Inicial (santuario S, spawn P)
#.S.P..###################
#......###################
#......###################
####.#####################  ┐
####.#####################  │ Corredor 1: largo, estrecho, sin luz.
####.#####################  │ 8 m de oscuridad — genera la primera tensión
####.#####################  ┘
##........#####........###
##......L.#####...E....###      Sala A (izq): emboscada    Sala B (der): cruce
##...E.................###   ←  Corredor 2 conecta A y B
##........#####........###
##........#####.L......###
###############........###
##################.#######  ┐
##################.#######  ┘ Corredor 3: hacia el Bruto
##############.........###
##############.L.....L.###      Sala C: arena del Bruto
##############....B....###      (dos linternas — que SE VEA el duelo)
##############.........###
##########################
```

## Intención de cada espacio (pacing)

1. **Sala Inicial — seguridad.** Santuario con luz carmesí. Aquí aprendes
   controles sin amenaza. La única salida es un corredor oscuro: el juego
   te pide cruzar un umbral, no te empuja.

2. **Corredor 1 — tensión sin peligro.** 8 metros, 2 m de ancho, cero luz
   propia (solo lo que llega de ambas puntas). No hay ningún enemigo.
   *El terror se construye antes del primer combate, no durante.*

3. **Sala A — primer duelo (diseñado como emboscada suave).** El Acechador
   patrulla cerca de la entrada; su linterna está al fondo, así que su
   silueta aparece a contraluz. Espacio de sobra para retroceder: aquí
   aprendes la regla "retroceder esquiva".

4. **Corredor 2 — decisión.** Conecta A y B en línea recta larga: ves la
   Sala B iluminada a lo lejos mientras dejas atrás la seguridad conocida.

5. **Sala B — el examen.** Otro Acechador, pero la sala tiene dos bocas
   (corredor 2 y corredor 3) y la linterna está descentrada: más sombra,
   más ángulos ciegos. Si sobreviviste A por suerte, B te lo cobra.

6. **Corredor 3 — el anuncio.** Corto y descendente en sensación (hacia el
   sur del mapa). Desde la boca ya se ven las DOS linternas de la arena:
   iluminación simétrica = "esto es una arena de jefe". Lenguaje clásico.

7. **Sala C — el Bruto.** Más grande, bien iluminada (el duelo debe verse).
   El Bruto no se aturde con tus golpes: toda la agresividad barata que te
   funcionó hasta aquí, muere aquí. Windup de 0.75 s pero 40 de daño:
   duelo puro de espaciado. Recompensa: 6 de esencia (= casi un nivel).

## Economía del nivel

- Esencia total disponible por "vuelta": 2+2+6 = **10**
- Primer nivel de daño: 4 · Segundo: 7 · Tercero: 10
- Matar todo una vez = nivel 1→2 y sobra. El Bruto se vuelve 4 golpes en
  lugar de 8 tras dos mejoras → la progresión SE SIENTE en el mismo enemigo.

## Checklist de validación (jugar 15 min y responder honesto)

- [ ] ¿El Corredor 1 genera "no quiero entrar ahí" aunque esté vacío?
- [ ] ¿El primer Acechador te mató o casi te mata la primera vez?
- [ ] ¿Retroceder ante el telegraph rojo se siente como esquivar de verdad?
- [ ] ¿Quedarte sin estamina en medio de un duelo da pánico?
- [ ] ¿Volver por tu esencia perdida se siente distinto (más tenso) que la primera pasada?
- [ ] ¿El Bruto se siente como un examen final y no como una esponja de daño?
- [ ] ¿Subir daño en el santuario produce ganas de "una vuelta más"?

**≥5 síes** → el loop funciona, pasar a Fase 2.
**<5 síes** → ajustar números/layout (NO añadir mecánicas) y repetir.
