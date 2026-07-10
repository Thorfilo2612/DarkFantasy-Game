# Dirección de Arte — *Luna Carmesí*

> Basado en las 5 referencias de `Imagenes Inspiración/`. Este documento
> traduce esas imágenes a reglas ejecutables. La paleta ya está cableada
> en el prototipo gris (linternas teal, santuario/esencia carmesí).

## La estética en una frase

**Siluetas negras contra cielos que sangran**: figuras acorazadas casi sin
detalle interno, recortadas contra una fuente de luz saturada (luna carmesí,
linterna espectral), en un mundo violeta-negro donde la niebla se come todo
lo que está a más de 30 metros.

## Qué dicen tus referencias

| Imagen | Lección |
|---|---|
| Peregrino pixel-art con eclipse rojo | **Un solo foco carmesí por escena.** La figura es silueta; el eclipse es el punto focal. Partículas de ceniza/chispas flotando. |
| Valle púrpura con castillo y murciélagos | **Profundidad por capas de valor**, no por detalle: primer plano oscuro → medio violeta → fondo casi luminoso. El cielo es el elemento más vivo del cuadro. |
| Jinete bajo la luna rosa | **La luna como personaje.** Composición vertical, cañón que encierra, un toque de fuego cálido abajo como contrapunto. |
| Caballero sentado en la nieve | **El héroe está cansado.** Armadura negra sin brillo heroico, nieve azulada, arquitectura gótica con detalle solo donde la luz toca. |
| Ruinas con linternas teal (captura de juego) | **La luz teal guía el camino.** Es exactamente nuestro lenguaje de navegación: teal = por aquí, carmesí = peligro/valor. |

## Paleta oficial

| Rol | Color | Hex | Uso |
|---|---|---|---|
| Base profunda | Negro violáceo | `#0A0713` | Sombras, niebla, cielo bajo |
| Base media | Violeta piedra | `#2B2438` | Arquitectura, suelo, roca |
| Base alta | Púrpura niebla | `#5C4A7A` | Montañas lejanas, neblina iluminada |
| **Acento frío** | Teal espectral | `#35C8D8` | Linternas, magia, guía de navegación |
| **Acento caliente** | Carmesí luna | `#C2273B` | Luna, sangre, esencia, telegraphs de enemigos |
| Neutro claro | Hueso/nieve | `#C9CFE0` | Nieve, mármol, huesos, luz de luna en superficies |

**Proporción 70/20/10:** 70% bases violeta-negras, 20% neutro claro y púrpuras,
10% acentos (y de ese 10%, el carmesí es siempre el más escaso — por eso manda).

### Reglas de luz
1. **Toda luz es diegética** (linterna, luna, magia). Cero luz de relleno.
2. Teal = seguridad/camino. Carmesí = peligro o valor. **Nunca invertir el código.**
3. La niebla es el techo del render: nada es 100% visible a >30 m.
4. Rim light violeta/teal en personajes: la silueta se lee antes que el detalle.

## Stylized Realism — la receta

- **Proporciones**: realistas con un ligero estiramiento heroico (~7.5 cabezas).
  Nada de proporciones chibi ni ojos anime gigantes: el "anime" está en la
  limpieza de las formas y el flow del cabello/capas, no en la cara.
- **Materiales**: PBR realista (metal, tela, piedra) pero con texturas de
  albedo *pintadas* con menos ruido que una foto — superficies grandes y legibles.
- **Referencia de calibración**: Code Vein (demasiado anime) ← **nosotros** → Lies of P (demasiado realista). El punto medio es Stellar Blade / FF XVI.
- **A resolver en el corredor de prueba de Fase 2** (no antes): shader de piel,
  cabello, y cuánto outline/rim tolera el estilo sin verse "cel-shaded barato".

## Motivos recurrentes
- La **luna/eclipse carmesí** visible en exteriores — reloj narrativo del mundo.
- Ceniza o nieve cayendo perpetuamente (partículas baratas, atmósfera infinita).
- Arquitectura gótica vertical que empequeñece al jugador.
- Estandartes y tela rasgada moviéndose con viento (vida en un mundo muerto).
