# SETUP — De cero a dungeon jugable

Sigue esto en orden. Los pasos 🔸 son tus commits de Git.

## 1. Git (5 min) — ANTES de abrir Unity

Abre PowerShell en `C:\Users\Home\Documents\DarkFantasy` y:

```powershell
git init
git add .
git commit -m "Fase 0-1: documentacion completa y codigo del prototipo"
```

🔸 **Ese es el Commit 1.** (El `.gitignore` ya está en la carpeta y excluye
la basura de Unity: Library, Temp, etc.)

> Nota: ejecuta `git init` DENTRO de la carpeta DarkFantasy, nunca en
> `C:\Users\Home` directamente.

## 2. Instalar Unity (30-60 min, casi todo descarga)

1. Ejecuta el `UnityHubSetup-x64.exe` que ya tienes en el Escritorio.
2. En Unity Hub → **Installs → Install Editor** → instala **Unity 6 LTS**
   (la versión 6000.x marcada como LTS). No instales módulos extra todavía
   (solo deja marcado "Microsoft Visual Studio" si no tienes editor de C#).

## 3. Crear el proyecto (5 min)

1. Unity Hub → **New Project**.
2. Plantilla: **Universal 3D** (es URP — importante).
3. Nombre: `DarkFantasyUnity`
4. Ubicación: `C:\Users\Home\Documents\DarkFantasy`
5. Create Project y espera (la primera vez tarda).

## 4. Meter los scripts (2 min)

1. Cierra Unity (o déjalo abierto, da igual).
2. Copia la carpeta `UnityDropIn\Scripts` dentro de
   `DarkFantasyUnity\Assets\` → debe quedar `DarkFantasyUnity\Assets\Scripts\...`
3. Vuelve a Unity y espera a que compile (barra de progreso abajo a la derecha).
   **No debe haber errores rojos en la consola.**

🔸 **Commit 2:**
```powershell
git add .
git commit -m "Proyecto Unity 6 URP creado con scripts Fase 0-1"
```

## 5. Generar el dungeon (1 clic)

1. En el menú superior de Unity: **Herramientas → Dark Fantasy →
   Generar Dungeon Gris (con techo)**.
2. Guarda la escena: `Ctrl+S` (guárdala como `Assets/Scenes/Prototype_Gray`).
3. Presiona **Play**.

Eso construyó: el dungeon completo, el jugador con todos sus componentes,
3 enemigos, el santuario, las linternas con parpadeo, la niebla y el HUD.

> ¿Quieres editar el layout? Abre
> `Assets/Scripts/Editor/GreyboxGenerator.cs`, edita el mapa ASCII y vuelve
> a generar. La variante "(sin techo)" del menú es para ver el nivel desde
> arriba en el editor.

🔸 **Commit 3** (tras guardar la escena):
```powershell
git add .
git commit -m "Dungeon gris jugable con loop completo"
```

## 6. Controles

| Acción | Tecla |
|---|---|
| Mover / Sprint / Saltar | WASD / Shift / Espacio |
| Atacar | Click izquierdo |
| Descansar en santuario | E |
| Mejorar daño en santuario | F |

El enemigo se pone **rojo** antes de golpear → camina hacia atrás y esquivas.

## Problemas comunes

| Síntoma | Causa / arreglo |
|---|---|
| Todo rosa/magenta | El proyecto no es URP → recrear con plantilla "Universal 3D" |
| Errores de `FindFirstObjectByType` | Versión de Unity vieja → usa Unity 6 (6000.x) |
| No se ve nada al dar Play | Normal: está oscuro a propósito. Camina hacia las luces |
| "2 Audio Listeners" en consola | Quedó una Main Camera vieja → bórrala y regenera |
| El mouse no gira la cámara | Haz click dentro de la ventana Game |
| Caes al vacío | Regenera el dungeon (borraste el suelo sin querer) |

## ¿Y después?

Juega 15 minutos y pasa el checklist de
`Documentation/LevelDesign_Fase1.md`. Con eso en mano, la próxima sesión
ajustamos números (daño, estamina, windups) según lo que sentiste.
