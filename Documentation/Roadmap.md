# Roadmap — *Luna Carmesí*

> 🔸 = punto de commit en Git (los hace Anthony; Claude avisa cuándo).
> Asume 10-15 h/semana reales. Las fechas son estimaciones, los GATES no:
> no se pasa de fase sin cumplir el criterio de salida.

## FASE 0 — Fundamentos ✅ (código listo, falta ejecutar)

- [x] Especificación y decisiones técnicas (Unity + C# + URP + Git)
- [x] Documentación inicial (GDD, ArtDirection, References, LevelDesign)
- [x] Código del First Person Controller desde cero
- [ ] Instalar Unity 6 LTS + crear proyecto `DarkFantasyUnity` (ver SETUP.md)
- [ ] 🔸 **Commit 1:** "Documentación y código Fase 0-1" (antes de abrir Unity)
- [ ] 🔸 **Commit 2:** "Proyecto Unity creado" (tras crear el proyecto y copiar scripts)
- [ ] Moverse por el dungeon generado: WASD, sprint, salto, headbob
- [ ] **Gate de salida:** entiendes qué hace cada script del controlador
  (no "compila", sino "podría explicarlo sin leerlo")

## FASE 1 — Prototipo gris (4-6 semanas)

- [ ] Generar dungeon con `Herramientas > Dark Fantasy > Generar Dungeon Gris`
- [ ] 🔸 **Commit 3:** "Dungeon gris jugable"
- [ ] Jugar el loop completo: explorar → pelear → morir → recuperar esencia → mejorar
- [ ] Pasar el checklist de `LevelDesign_Fase1.md` (≥5/7 síes)
- [ ] Iterar números (daño, estamina, windups) hasta que el combate se sienta justo
- [ ] Iterar el mapa ASCII al menos 2 veces (probar layouts alternativos)
- [ ] 🔸 **Commit por cada iteración significativa** ("Ajuste de combate: ...")
- [ ] **Gate de salida:** el checklist de validación da ≥5/7 con un tester
  que NO seas tú (amigo, primo, quien sea — mírale la cara mientras juega)

## FASE 2 — Dirección de arte (3-4 semanas, se solapa con Fase 1)

- [ ] Estudiar Blender: curso Donut de Blender Guru (parte modelado; ignorar render)
- [ ] Modelar 1 espada low-poly + 1 Acechador (mid-poly, sin rig aún)
- [ ] Corredor de prueba de 20 m: resolver el shader look (rim light, niebla, PBR pintado)
- [ ] Validar la paleta `ArtDirection.md` en movimiento, no en still
- [ ] 🔸 **Commit:** "Corredor de prueba de arte"
- [ ] **Gate de salida:** un screenshot del corredor que podrías publicar
  y alguien diría "¿qué juego es ese?" (y no "¿qué asset pack es ese?")

## FASE 3 — Slice vertical (2-3 meses)

- [ ] 1 nivel completo con arte final (el dungeon gris re-vestido)
- [ ] 2 enemigos con modelos y animaciones (Mixamo para prototipar rigs)
- [ ] 1-2 armas + 1 hechizo/poder
- [ ] Audio: pasos, golpes, ambiente (freesound.org + Audacity al inicio)
- [ ] Migrar IA a NavMesh · HUD real (UI Toolkit) · menú de pausa
- [ ] 🔸 **Commits semanales mínimo**
- [ ] **Gate de salida:** 15 minutos jugables que un desconocido termina
  y pregunta "¿y qué sigue?"

## FASE 4 — Decisión comercial (solo si Fase 3 valida)

- [ ] Página de Steam temprana + trailer de 60 s del slice
- [ ] Devlogs (YouTube/TikTok) — el material de Fases 1-3 ES contenido
- [ ] Meta: wishlists antes de comprometer 1+ año más

## Deuda técnica consciente (elegida a propósito, se paga en Fase 3)

| Atajo actual | Por qué está bien AHORA | Cuándo se paga |
|---|---|---|
| HUD con OnGUI | Cero setup de escena | Fase 3 → UI Toolkit |
| IA sin NavMesh (CharacterController) | Cero dependencias, suficiente en corredores | Fase 3 → NavMesh |
| Input Manager clásico | Funciona out-of-the-box | Fase 3 → Input System (mando) |
| Enemigos = cápsulas con "ojo" | El combate se valida sin arte | Fase 2-3 → modelos |
| Sin guardado | El nivel se recorre en minutos | Fase 3 → JSON simple |
