using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// ============================================================================
// GENERADOR DE DUNGEON GRIS (Fase 1)
// Menú: Herramientas > Dark Fantasy > Generar Dungeon Gris
//
// Lee el mapa ASCII de abajo y construye TODO el nivel jugable:
// geometría, jugador con todos sus componentes, enemigos, santuario,
// linternas con parpadeo, niebla y luz ambiental. Un clic → Play.
//
// Símbolos del mapa:
//   #  muro (roca sólida)          .  suelo
//   P  spawn del jugador           S  santuario (hoguera)
//   E  enemigo normal              B  enemigo pesado (bruto)
//   L  linterna (luz teal)
//
// Edita el mapa, vuelve a generar, y prueba. Iterar el layout toma segundos.
// ============================================================================
public static class GreyboxGenerator
{
    const float Cell = 2f;        // metros por celda
    const float WallHeight = 3.6f;

    // Paleta del prototipo — sale de Documentation/ArtDirection.md:
    // base violeta-negra, acento teal (guía), acento carmesí (peligro/valor).
    static readonly Color FloorColor = new Color(0.168f, 0.161f, 0.188f);
    static readonly Color WallColor = new Color(0.271f, 0.255f, 0.306f);
    static readonly Color CeilingColor = new Color(0.149f, 0.141f, 0.169f);
    static readonly Color EnemyColor = new Color(0.110f, 0.106f, 0.133f);
    static readonly Color BruteColor = new Color(0.165f, 0.082f, 0.094f);
    static readonly Color EyeColor = new Color(0.882f, 0.227f, 0.310f);
    static readonly Color ShrineColor = new Color(0.788f, 0.812f, 0.878f);
    static readonly Color LanternLight = new Color(0.208f, 0.784f, 0.847f);
    static readonly Color ShrineLight = new Color(0.761f, 0.157f, 0.235f);
    static readonly Color AmbientColor = new Color(0.078f, 0.063f, 0.122f);
    static readonly Color FogColor = new Color(0.039f, 0.027f, 0.075f);

    // ---- EL MAPA (26 columnas × 22 filas, celda = 2 m) ----
    // Sala inicial → corredor largo → Sala A (emboscada) → corredor este
    // → Sala B (cruce) → corredor sur → Sala C (el Bruto).
    static readonly string[] Map =
    {
        "##########################",
        "#......###################",
        "#.S.P..###################",
        "#......###################",
        "#......###################",
        "####.#####################",
        "####.#####################",
        "####.#####################",
        "####.#####################",
        "##........#####........###",
        "##......L.#####...E....###",
        "##...E.................###",
        "##........#####........###",
        "##........#####.L......###",
        "###############........###",
        "##################.#######",
        "##################.#######",
        "##############.........###",
        "##############.L.....L.###",
        "##############....B....###",
        "##############.........###",
        "##########################",
    };

    [MenuItem("Herramientas/Dark Fantasy/Generar Dungeon Gris (con techo)")]
    public static void GenerateWithCeiling() => Generate(true);

    [MenuItem("Herramientas/Dark Fantasy/Generar Dungeon Gris (sin techo, para editar)")]
    public static void GenerateWithoutCeiling() => Generate(false);

    static void Generate(bool ceiling)
    {
        // Limpiar generación anterior
        DestroyIfExists("DUNGEON_GRIS");
        DestroyIfExists("JUGADOR");
        DestroyIfExists("SISTEMAS");

        var mats = CreateMaterials();
        var root = new GameObject("DUNGEON_GRIS").transform;
        var floors = NewGroup("Suelo", root);
        var walls = NewGroup("Muros", root);
        var ceilings = NewGroup("Techo", root);
        var lights = NewGroup("Luces", root);
        var enemies = NewGroup("Enemigos", root);

        Vector3 playerSpawn = Vector3.zero;
        bool foundPlayer = false;
        int enemyCount = 0;

        for (int row = 0; row < Map.Length; row++)
        {
            for (int col = 0; col < Map[row].Length; col++)
            {
                char c = Map[row][col];
                Vector3 pos = CellCenter(col, row);

                if (c == '#')
                {
                    // Solo levantar muros que tocan espacio jugable (el resto es relleno)
                    if (HasFloorNeighbor(col, row))
                    {
                        var wall = Cube("Muro", walls, mats.wall);
                        wall.transform.position = pos + Vector3.up * (WallHeight / 2f);
                        wall.transform.localScale = new Vector3(Cell, WallHeight, Cell);
                    }
                    continue;
                }

                // Toda celda no-muro lleva suelo (y techo opcional)
                var floor = Cube("Suelo", floors, mats.floor);
                floor.transform.position = pos + Vector3.down * 0.1f;
                floor.transform.localScale = new Vector3(Cell, 0.2f, Cell);

                if (ceiling)
                {
                    var ceil = Cube("Techo", ceilings, mats.ceiling);
                    ceil.transform.position = pos + Vector3.up * (WallHeight + 0.1f);
                    ceil.transform.localScale = new Vector3(Cell, 0.2f, Cell);
                }

                switch (c)
                {
                    case 'P': playerSpawn = pos; foundPlayer = true; break;
                    case 'E': BuildEnemy(pos, enemies, mats, false); enemyCount++; break;
                    case 'B': BuildEnemy(pos, enemies, mats, true); enemyCount++; break;
                    case 'L': BuildLantern(pos, lights, mats); break;
                    case 'S': BuildShrine(pos, lights, mats); break;
                }
            }
        }

        SetupAtmosphere();
        CleanDefaultSceneObjects();

        if (!foundPlayer)
        {
            Debug.LogError("El mapa no tiene 'P' (spawn del jugador).");
            return;
        }
        var player = BuildPlayer(playerSpawn);
        BuildSystems();

        Selection.activeGameObject = player;
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log($"Dungeon generado: {enemyCount} enemigos. Guarda la escena (Ctrl+S) y presiona Play.");
    }

    // ------------------------------------------------------------------ mapa

    static Vector3 CellCenter(int col, int row) => new Vector3(col * Cell, 0f, -row * Cell);

    static char At(int col, int row)
    {
        if (row < 0 || row >= Map.Length) return '#';
        if (col < 0 || col >= Map[row].Length) return '#';
        return Map[row][col];
    }

    static bool HasFloorNeighbor(int col, int row)
    {
        for (int dr = -1; dr <= 1; dr++)
            for (int dc = -1; dc <= 1; dc++)
                if ((dr != 0 || dc != 0) && At(col + dc, row + dr) != '#')
                    return true;
        return false;
    }

    // ------------------------------------------------------------ constructores

    static GameObject BuildPlayer(Vector3 spawn)
    {
        var player = new GameObject("JUGADOR");
        player.tag = "Player";
        player.transform.position = spawn + Vector3.up * 0.05f;

        var cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.35f;
        cc.center = new Vector3(0f, 0.9f, 0f);

        var holder = new GameObject("CameraHolder").transform;
        holder.SetParent(player.transform, false);
        holder.localPosition = new Vector3(0f, 1.62f, 0f);

        var camGO = new GameObject("Camara");
        camGO.transform.SetParent(holder, false);
        var cam = camGO.AddComponent<Camera>();
        cam.fieldOfView = 70f;
        cam.nearClipPlane = 0.05f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = FogColor;
        camGO.AddComponent<AudioListener>();
        camGO.tag = "MainCamera";

        var fpc = player.AddComponent<FirstPersonController>();
        fpc.cameraHolder = holder;
        player.AddComponent<PlayerStamina>();
        player.AddComponent<Health>();
        player.AddComponent<PlayerStats>();
        player.AddComponent<PlayerCombat>();
        player.AddComponent<Interactor>();

        return player;
    }

    static void BuildEnemy(Vector3 pos, Transform parent, Mats mats, bool brute)
    {
        var enemy = new GameObject(brute ? "Bruto" : "Acechador");
        enemy.transform.SetParent(parent);
        enemy.transform.position = pos + Vector3.up * 0.05f;
        enemy.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        float height = brute ? 2.3f : 1.8f;

        var cc = enemy.AddComponent<CharacterController>();
        cc.height = height;
        cc.radius = brute ? 0.55f : 0.4f;
        cc.center = new Vector3(0f, height / 2f, 0f);

        // Cuerpo visual (el CharacterController es el collider real)
        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Cuerpo";
        Object.DestroyImmediate(body.GetComponent<CapsuleCollider>());
        body.transform.SetParent(enemy.transform, false);
        body.transform.localPosition = new Vector3(0f, height / 2f, 0f);
        body.transform.localScale = brute
            ? new Vector3(1.1f, height / 2f, 1.1f)
            : new Vector3(0.8f, height / 2f, 0.8f);
        body.GetComponent<Renderer>().sharedMaterial = brute ? mats.brute : mats.enemy;

        // "Ojo" frontal: permite leer hacia dónde mira el enemigo
        var eye = GameObject.CreatePrimitive(PrimitiveType.Cube);
        eye.name = "Ojo";
        Object.DestroyImmediate(eye.GetComponent<BoxCollider>());
        eye.transform.SetParent(enemy.transform, false);
        eye.transform.localPosition = new Vector3(0f, height * 0.8f, brute ? 0.5f : 0.35f);
        eye.transform.localScale = new Vector3(0.4f, 0.12f, 0.12f);
        eye.GetComponent<Renderer>().sharedMaterial = mats.eye;

        var health = enemy.AddComponent<EnemyHealth>();
        var ai = enemy.AddComponent<EnemyAI>();

        if (brute)
        {
            health.max = 150f;
            health.essenceReward = 6;
            health.canBeStaggered = false; // el Bruto no se aturde: respétalo
            ai.walkSpeed = 1.6f;
            ai.chaseSpeed = 3.0f;
            ai.attackRange = 2.4f;
            ai.attackDamage = 40f;
            ai.windupTime = 0.75f;  // pega durísimo, pero avisa más
            ai.recoverTime = 1.1f;
        }
    }

    static void BuildLantern(Vector3 pos, Transform parent, Mats mats)
    {
        var lantern = new GameObject("Linterna");
        lantern.transform.SetParent(parent);
        lantern.transform.position = pos;

        var post = Cube("Poste", lantern.transform, mats.wall);
        post.transform.localPosition = Vector3.up * 0.65f;
        post.transform.localScale = new Vector3(0.28f, 1.3f, 0.28f);

        var lightGO = new GameObject("Luz");
        lightGO.transform.SetParent(lantern.transform, false);
        lightGO.transform.localPosition = Vector3.up * 1.6f;
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = LanternLight;
        light.range = 8f;
        light.intensity = 2.2f;
        var flicker = lightGO.AddComponent<LightFlicker>();
        flicker.baseIntensity = 2.2f;
        flicker.amount = 0.7f;
    }

    static void BuildShrine(Vector3 pos, Transform parent, Mats mats)
    {
        var shrine = new GameObject("Santuario");
        shrine.transform.SetParent(parent);
        shrine.transform.position = pos;

        var pillar = Cube("Piedra", shrine.transform, mats.shrine);
        pillar.transform.localPosition = Vector3.up * 0.75f;
        pillar.transform.localScale = new Vector3(0.8f, 1.5f, 0.8f);

        var lightGO = new GameObject("Luz");
        lightGO.transform.SetParent(shrine.transform, false);
        lightGO.transform.localPosition = Vector3.up * 1.9f;
        var light = lightGO.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = ShrineLight;
        light.range = 9f;
        light.intensity = 2.6f;
        var flicker = lightGO.AddComponent<LightFlicker>();
        flicker.baseIntensity = 2.6f;
        flicker.amount = 0.4f;
        flicker.speed = 1.5f;

        shrine.AddComponent<Shrine>();
    }

    static void BuildSystems()
    {
        var systems = new GameObject("SISTEMAS");
        systems.AddComponent<GameManager>();
        systems.AddComponent<HUD>();
    }

    // ------------------------------------------------------------- atmósfera

    static void SetupAtmosphere()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = AmbientColor;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = FogColor;
        RenderSettings.fogDensity = 0.045f;
        RenderSettings.skybox = null;
    }

    static void CleanDefaultSceneObjects()
    {
        // Sin sol: toda la luz del dungeon es diegética (linternas y santuario)
        foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (light.type == LightType.Directional)
                Object.DestroyImmediate(light.gameObject);

        // Fuera cámaras/listeners por defecto (el jugador trae los suyos)
        foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            Object.DestroyImmediate(cam.gameObject);
    }

    // ------------------------------------------------------------ utilidades

    struct Mats
    {
        public Material floor, wall, ceiling, enemy, brute, eye, shrine;
    }

    static Mats CreateMaterials()
    {
        EnsureFolder("Assets", "Art");
        EnsureFolder("Assets/Art", "Greybox");
        return new Mats
        {
            floor = MakeMaterial("Suelo", FloorColor),
            wall = MakeMaterial("Muro", WallColor),
            ceiling = MakeMaterial("Techo", CeilingColor),
            enemy = MakeMaterial("Enemigo", EnemyColor),
            brute = MakeMaterial("Bruto", BruteColor),
            eye = MakeMaterial("Ojo", EyeColor),
            shrine = MakeMaterial("Santuario", ShrineColor),
        };
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder($"{parent}/{name}"))
            AssetDatabase.CreateFolder(parent, name);
    }

    static Material MakeMaterial(string name, Color color)
    {
        string path = $"Assets/Art/Greybox/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.color = color;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Transform NewGroup(string name, Transform parent)
    {
        var group = new GameObject(name).transform;
        group.SetParent(parent);
        return group;
    }

    static GameObject Cube(string name, Transform parent, Material mat)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.SetParent(parent);
        cube.GetComponent<Renderer>().sharedMaterial = mat;
        return cube;
    }

    static void DestroyIfExists(string name)
    {
        var existing = GameObject.Find(name);
        if (existing != null) Object.DestroyImmediate(existing);
    }
}
