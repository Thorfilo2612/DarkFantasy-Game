# Referencias — *Luna Carmesí*

## Visuales (en `Imagenes Inspiración/`)

| Archivo | Qué es | Qué tomamos |
|---|---|---|
| `009cf4...jpg` | Peregrino pixel-art bajo eclipse rojo | Foco carmesí único, silueta, partículas de ceniza |
| `07bcf3...jpg` | Valle púrpura, castillo, murciélagos (estilo portada 80s) | Profundidad por capas de valor, cielo vivo vs. tierra muerta |
| `ca974a...jpg` | Jinete oscuro bajo luna rosa | La luna como personaje, composición vertical opresiva |
| `images (1).jpg` | Caballero exhausto en la nieve | El héroe cansado, armadura sin brillo, nieve azulada |
| `images.jpg` | Ruinas góticas con linternas teal (captura in-game) | Lenguaje de navegación por luz teal — nuestra guía jugable |

## Juegos — qué estudiar de cada uno

### Gameplay en primera persona
- **King's Field IV (2001)** — ritmo lento y deliberado; el nivel ES el enemigo.
  Estudiar: cómo un pasillo con UNA trampa enseña paranoia permanente.
- **Lunacid (2023)** — hecho casi en solitario en Unity. Nuestra prueba de
  que este proyecto es viable. Estudiar: alcance de contenido, cómo hace
  mucho con pocos assets, iluminación diegética.
- **Dread Delusion (2024)** — dirección de arte fortísima con presupuesto
  mínimo. Estudiar: cielos pintados como identidad visual.
- **Dark Messiah of Might and Magic (2006)** — el mejor melee FP de la
  historia. Estudiar: peso del golpe (hitstop, sonido, sacudida de cámara)
  y el patadón — física como recompensa.

### Combate y estructura soulslike
- **Dark Souls 1** — economía de almas, hogueras que reviven el mundo,
  atajos que convierten el mapa en un truco de magia.
- **Bloodborne** — agresividad recompensada; violencia como estética.
- **Lies of P** — el estándar moderno de "peso" en animaciones melee.

### Dirección de arte (anime realista oscuro)
- **Code Vein** — el techo de "anime" que toleramos (nosotros: menos).
- **Final Fantasy XVI** — fantasía oscura AAA con caras semi-anime.
- **Stellar Blade** — el punto medio exacto de stylized realism que buscamos.
- **Elden Ring** — cómo la escala arquitectónica cuenta historia sin texto.

## Técnica (para ir estudiando)
- URP + luces puntuales con shadows: presupuesto de ~4-6 luces con sombra
  por escena en gama media.
- Partículas de ceniza/polvo: un ParticleSystem global que sigue al jugador.
- Shader de rim light para siluetas (Fase 2, en el corredor de prueba).
