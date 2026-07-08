using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Автогенератор уровней. Работает ТОЛЬКО в редакторе (папка Editor).
///
/// Как пользоваться:
///  1. Соберите все префабы по docs/02-prefabs-scenes.md и положите в Assets/Prefabs
///     (имена важны: Player, Platform, Desk, Bench, Books, EnemyDvoyka, EnemyFormula,
///     EnemyNK, Five, Answer, Checkpoint, DeathZone, Projectile, Boss, GameManager, GameUI).
///  2. Откройте нужную сцену (Level1..Level4).
///  3. Меню Unity: «Экзамены → Построить Level N».
/// Скрипт расставит землю, платформы, врагов, пятёрки, чекпоинты, арену босса,
/// настроит камеру и зону смерти. Повторный запуск удаляет старую расстановку
/// (объект LEVEL_ROOT) и строит заново — можно править данные и перегенерировать.
/// </summary>
public static class LevelBuilder
{
    private const string PrefabPath = "Assets/Prefabs/";

    // Контейнеры для порядка в иерархии
    private static Transform root, ground, obstacles, enemies, collect, checkpoints, arena;
    private static readonly List<string> missing = new List<string>();

    // ================== ПУНКТЫ МЕНЮ ==================

    [MenuItem("Экзамены/Построить Level 1")]
    public static void BuildLevel1()
    {
        if (!Begin()) return;

        GroundSpan(-2, 10); GroundSpan(12, 18); GroundSpan(20, 30);
        GroundSpan(32, 40); GroundSpan(42, 53);

        // Платформы над пропастями
        Plat(11f, 1.5f, 2f); Plat(19f, 1.8f, 2f); Plat(31f, 2f, 2f);

        Bench(7f); Desk(26f); Books(45f);

        Dvoyka(15f, 1.5f); Dvoyka(25f, 2.5f); Dvoyka(47f, 2.5f);

        FiveRow(5f, 1.6f, 4);
        FiveRow(10.2f, 2.6f, 3);   // над первой платформой
        FiveRow(18.2f, 2.9f, 3);
        FiveRow(30.2f, 3.1f, 3);
        FiveRow(48.5f, 1.6f, 3);

        CheckpointAt(24f);

        // Арена: 4 снаряда в серии, пауза 1.2, скорость 6, усталость 4 сек
        BuildArena(53f, 4, 1.2f, 6f, 4f);

        Finish("Level 1", 64f, Hex("#7EC8E3"), maxCamX: 59.5f);
    }

    [MenuItem("Экзамены/Построить Level 2")]
    public static void BuildLevel2()
    {
        if (!Begin()) return;

        GroundSpan(-2, 8); GroundSpan(10, 16); GroundSpan(18.5f, 26);
        GroundSpan(28, 34); GroundSpan(36.5f, 44); GroundSpan(46, 55);

        Plat(9f, 1.6f, 1.6f); Plat(17.2f, 1.8f, 1.8f); Plat(27f, 2f, 1.6f);
        Plat(35.2f, 1.8f, 1.8f); Plat(45f, 2f, 1.6f);
        // «Лесенка-матрица» на четвёртом блоке
        Plat(30f, 2.2f, 1.5f); Plat(32.5f, 3.4f, 1.5f);

        Desk(5f); Bench(21f); Desk(40f); Books(50f);

        Dvoyka(13f, 2f); Dvoyka(22f, 2.5f); Dvoyka(41f, 2.5f);
        Formula(21f, 3f, new Vector2(-2.5f, 0), new Vector2(2.5f, 0)); // прямо над скамейкой
        Formula(48f, 2.8f, new Vector2(-2.5f, 0), new Vector2(2.5f, 0));
        NK(52f, 2f, 3f);

        FiveRow(4f, 1.6f, 3);
        Five(9f, 2.6f); Five(17.2f, 2.8f); Five(27f, 3f); Five(45f, 3f);
        FiveRow(31.7f, 4.4f, 3);   // награда на вершине лесенки
        FiveRow(38f, 1.6f, 4);
        FiveRow(52.5f, 1.6f, 3);

        CheckpointAt(24f); CheckpointAt(43f);

        BuildArena(55f, 5, 1.1f, 6f, 4f);

        Finish("Level 2", 66f, Hex("#B39DDB"), maxCamX: 61.5f);
    }

    [MenuItem("Экзамены/Построить Level 3")]
    public static void BuildLevel3()
    {
        if (!Begin()) return;

        GroundSpan(-2, 8); GroundSpan(10, 15); GroundSpan(17, 24);
        GroundSpan(26, 31); GroundSpan(33, 42); GroundSpan(44, 50); GroundSpan(52, 60);

        Plat(9f, 1.6f, 1.6f); Plat(16f, 1.8f, 1.6f); Plat(25f, 2f, 1.6f);
        Plat(32f, 1.8f, 1.6f); Plat(43f, 1.6f, 1.6f); Plat(51f, 1.8f, 1.6f);
        // Вертикальная секция «лестница вверх»
        Plat(35f, 2.2f, 1.5f); Plat(38f, 3.6f, 1.5f); Plat(41f, 5f, 1.5f);

        Bench(6f); Books(20f); Desk(46f); Books(56f);

        Dvoyka(12f, 1.8f); Dvoyka(28f, 1.8f);
        Formula(21f, 2.6f, new Vector2(-2.5f, 0), new Vector2(2.5f, 0));
        Formula(36.5f, 3f, new Vector2(0, -1.2f), new Vector2(0, 1.2f)); // вертикальная «синусоида»
        Formula(56f, 2.8f, new Vector2(-2f, 0), new Vector2(2f, 0));
        NK(47f, 2f, 3.5f); NK(54f, 1.5f, 3.5f);

        FiveRow(4f, 1.6f, 3);
        Five(9f, 2.6f); Five(16f, 2.8f); Five(25f, 3f); Five(32f, 2.8f);
        FiveRow(40.3f, 6f, 3);   // награда на вершине лестницы
        FiveRow(48f, 1.6f, 3);
        FiveRow(58f, 1.6f, 3);

        CheckpointAt(22f); CheckpointAt(48f);

        BuildArena(60f, 5, 1.0f, 7f, 4f);

        Finish("Level 3", 71f, Hex("#26A69A"), maxCamX: 66.5f);
    }

    [MenuItem("Экзамены/Построить Level 4")]
    public static void BuildLevel4()
    {
        if (!Begin()) return;

        GroundSpan(-2, 6); GroundSpan(8, 13); GroundSpan(15, 19.5f);
        GroundSpan(21.5f, 26); GroundSpan(28, 33); GroundSpan(35, 40);
        GroundSpan(42, 47.5f); GroundSpan(50.5f, 57.5f); GroundSpan(60.5f, 66);

        Plat(7f, 1.6f, 1.4f); Plat(14f, 1.8f, 1.4f); Plat(20.5f, 1.8f, 1.4f);
        Plat(27f, 2f, 1.4f); Plat(34f, 1.8f, 1.4f); Plat(41f, 1.8f, 1.4f);
        // Широкие пропасти с узкими платформами — «рулетка»
        Plat(49f, 1.8f, 1.2f); Plat(59f, 2f, 1.2f);
        // Скрытый путь наверх к бонусным пятёркам
        Plat(45f, 2.2f, 1.2f); Plat(43f, 3.8f, 1.2f);

        Bench(11f); Desk(36.5f); Books(52f); Books(63f);

        Dvoyka(10f, 1.5f, 2.5f); Dvoyka(30f, 2f, 2.5f); Dvoyka(54f, 2f, 2.5f);
        Formula(17f, 2.8f, new Vector2(-2f, 0), new Vector2(2f, 0));
        Formula(36.5f, 2.6f, new Vector2(-2f, 0), new Vector2(2f, 0)); // над партой!
        Formula(62.8f, 2.6f, new Vector2(-1.5f, 0), new Vector2(1.5f, 0));
        NK(23f, 1.8f, 3.5f); NK(44f, 2f, 3.5f); NK(61.5f, 1f, 3.5f);

        FiveRow(3f, 1.6f, 3);
        Five(7f, 2.6f); Five(14f, 2.8f); Five(27f, 3f); Five(41f, 2.8f);
        Five(49f, 2.8f); Five(59f, 3f);
        FiveRow(42.4f, 5f, 4);   // скрытая цепочка высоко
        FiveRow(31f, 1.6f, 3);
        FiveRow(55f, 1.6f, 3);

        CheckpointAt(17f); CheckpointAt(43f); CheckpointAt(55f);

        BuildArena(66f, 6, 0.9f, 7.5f, 3f);

        Finish("Level 4", 77f, Hex("#3F51B5"), maxCamX: 72.5f);
    }

    // ================== КАРКАС ПОСТРОЕНИЯ ==================

    /// <summary>Проверка префабов, очистка старой расстановки, создание контейнеров.</summary>
    private static bool Begin()
    {
        if (!CheckPrefabs()) return false;

        // Удаляем прошлую генерацию, чтобы можно было перестраивать
        GameObject old = GameObject.Find("LEVEL_ROOT");
        if (old != null) Object.DestroyImmediate(old);

        root = new GameObject("LEVEL_ROOT").transform;
        ground      = Container("--Ground--");
        obstacles   = Container("--Obstacles--");
        enemies     = Container("--Enemies--");
        collect     = Container("--Collectables--");
        checkpoints = Container("--Checkpoints--");
        arena       = Container("--BossArena--");

        EnsureSingletons();
        return true;
    }

    /// <summary>Финал: зона смерти, камера, пометка сцены изменённой.</summary>
    private static void Finish(string levelName, float levelLength, Color bg, float maxCamX)
    {
        // Зона смерти под всем уровнем
        GameObject dz = Spawn("DeathZone", levelLength / 2f - 5f, -5f, root);
        dz.transform.localScale = new Vector3(levelLength + 40f, 1f, 1f);

        SetupCamera(bg, maxCamX);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log($"[LevelBuilder] {levelName} построен. Не забудьте сохранить сцену (Ctrl+S).");
    }

    private static Transform Container(string name)
    {
        Transform t = new GameObject(name).transform;
        t.SetParent(root, false);
        return t;
    }

    /// <summary>GameManager, Player, GameUI, EventSystem — по одному на сцену, вне LEVEL_ROOT.</summary>
    private static void EnsureSingletons()
    {
        if (GameObject.Find("GameManager") == null)
            PrefabUtility.InstantiatePrefab(Prefab("GameManager"));

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
            player = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("Player"));
        player.transform.position = new Vector3(0f, 1f, 0f); // стартовая точка

        if (GameObject.Find("GameUI") == null)
            PrefabUtility.InstantiatePrefab(Prefab("GameUI"));

        if (Object.FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private static void SetupCamera(Color bg, float maxX)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            cam = new GameObject("Main Camera", typeof(Camera)).GetComponent<Camera>();
            cam.tag = "MainCamera";
        }
        cam.orthographic = true;
        cam.orthographicSize = 8f;                 // портрет: видно ~9 юнитов в ширину
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = bg;                  // цвет фона уровня
        cam.transform.position = new Vector3(2.5f, 5f, -10f);

        CameraFollow follow = cam.GetComponent<CameraFollow>();
        if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.minX = 2.5f;
        follow.maxX = maxX;
        follow.minY = 5f;
        follow.maxY = 9f;
    }

    // ================== ПОМОЩНИКИ РАССТАНОВКИ ==================

    /// <summary>Блок земли от x0 до x1 (мировые координаты, верх на Y = 0.5).</summary>
    private static void GroundSpan(float x0, float x1)
    {
        GameObject go = Spawn("Platform", (x0 + x1) / 2f, 0f, ground);
        go.transform.localScale = new Vector3(x1 - x0, 1f, 1f);
    }

    /// <summary>Висячая платформа шириной w с центром (x, y).</summary>
    private static void Plat(float x, float y, float w)
    {
        GameObject go = Spawn("Platform", x, y, ground);
        go.transform.localScale = new Vector3(w, 0.4f, 1f);
    }

    // Препятствия ставятся на верх земли (Y = 0.5)
    private static void Desk(float x)  => Spawn("Desk", x, 0.5f, obstacles);
    private static void Books(float x) => Spawn("Books", x, 0.5f, obstacles);
    private static void Bench(float x) => Spawn("Bench", x, 0.65f, obstacles); // центр скамейки чуть выше пола

    private static void Dvoyka(float x, float range, float speed = 2f)
    {
        Enemy e = Spawn("EnemyDvoyka", x, 1f, enemies).GetComponent<Enemy>();
        e.moveType = Enemy.MoveType.WalkPatrol;
        e.patrolOffsetA = new Vector2(-range, 0);
        e.patrolOffsetB = new Vector2(range, 0);
        e.moveSpeed = speed;
    }

    private static void Formula(float x, float y, Vector2 offsetA, Vector2 offsetB, float speed = 2.5f)
    {
        Enemy e = Spawn("EnemyFormula", x, y, enemies).GetComponent<Enemy>();
        e.moveType = Enemy.MoveType.FlyPatrol;
        e.patrolOffsetA = offsetA;
        e.patrolOffsetB = offsetB;
        e.moveSpeed = speed;
    }

    private static void NK(float x, float range, float speed = 3f)
    {
        Enemy e = Spawn("EnemyNK", x, 1f, enemies).GetComponent<Enemy>();
        e.moveType = Enemy.MoveType.WalkPatrol;
        e.patrolOffsetA = new Vector2(-range, 0);
        e.patrolOffsetB = new Vector2(range, 0);
        e.moveSpeed = speed;
    }

    private static void Five(float x, float y) => Spawn("Five", x, y, collect);

    /// <summary>Ряд из count пятёрок с шагом step, начиная с x.</summary>
    private static void FiveRow(float x, float y, int count, float step = 0.8f)
    {
        for (int i = 0; i < count; i++)
            Five(x + i * step, y);
    }

    private static void CheckpointAt(float x) => Spawn("Checkpoint", x, 0.5f, checkpoints);

    /// <summary>
    /// Арена босса шириной 11 юнитов начиная с xLeft:
    /// пол, низкая стена-порог слева, высокая стена справа, боковая платформа,
    /// босс с настройками сложности, точки спавна «правильных ответов»,
    /// чекпоинт перед входом.
    /// </summary>
    private static void BuildArena(float xLeft, int shots, float delay, float projSpeed, float tired)
    {
        GroundSpanIn(arena, xLeft, xLeft + 11f);

        // Левый порог низкий (легко запрыгнуть внутрь), правая стена высокая
        Wall(xLeft + 0.25f, 1.1f, 1.2f);
        Wall(xLeft + 10.75f, 2.5f, 4f);

        // Платформа, с которой удобно прыгать боссу на голову
        GameObject side = Spawn("Platform", xLeft + 1.8f, 2f, arena);
        side.transform.localScale = new Vector3(1.5f, 0.4f, 1f);

        // Чекпоинт перед входом — после смерти игрок вернётся к боссу
        CheckpointAt(xLeft - 1.5f);

        // Босс (пол на 0.5 + половина высоты босса 1.1)
        GameObject bossGO = Spawn("Boss", xLeft + 8f, 1.6f, arena);
        BossController boss = bossGO.GetComponent<BossController>();
        boss.shotsPerSeries = shots;
        boss.delayBetweenShots = delay;
        boss.projectileSpeed = projSpeed;
        boss.tiredDuration = tired;
        boss.projectilePrefab = Prefab("Projectile");
        boss.answerPrefab = Prefab("Answer");

        // Точка вылета снарядов (в сторону входа)
        Transform fire = bossGO.transform.Find("FirePoint");
        if (fire == null)
        {
            fire = new GameObject("FirePoint").transform;
            fire.SetParent(bossGO.transform, false);
            fire.localPosition = new Vector3(-0.8f, 0.5f, 0f);
        }
        boss.firePoint = fire;

        // Точки спавна «правильных ответов»
        boss.answerSpawnPoints = new Transform[]
        {
            AnswerPoint(xLeft + 2f, 2.5f),
            AnswerPoint(xLeft + 5.5f, 3.2f),
            AnswerPoint(xLeft + 8.5f, 2.5f)
        };
    }

    private static void Wall(float x, float y, float height)
    {
        GameObject w = Spawn("Platform", x, y, arena);
        w.transform.localScale = new Vector3(0.5f, height, 1f);
    }

    private static Transform AnswerPoint(float x, float y)
    {
        Transform t = new GameObject("AnswerSpawn").transform;
        t.SetParent(arena, false);
        t.position = new Vector3(x, y, 0f);
        return t;
    }

    private static void GroundSpanIn(Transform parent, float x0, float x1)
    {
        GameObject go = Spawn("Platform", (x0 + x1) / 2f, 0f, parent);
        go.transform.localScale = new Vector3(x1 - x0, 1f, 1f);
    }

    // ================== СЛУЖЕБНОЕ ==================

    private static GameObject Spawn(string prefabName, float x, float y, Transform parent)
    {
        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(Prefab(prefabName));
        go.transform.position = new Vector3(x, y, 0f);
        go.transform.SetParent(parent, true);
        return go;
    }

    private static GameObject Prefab(string name)
    {
        GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath + name + ".prefab");
        if (go == null && !missing.Contains(name)) missing.Add(name);
        return go;
    }

    /// <summary>Проверяем, что все нужные префабы созданы, иначе показываем список.</summary>
    private static bool CheckPrefabs()
    {
        missing.Clear();
        string[] required =
        {
            "GameManager", "Player", "Platform", "Desk", "Bench", "Books",
            "EnemyDvoyka", "EnemyFormula", "EnemyNK", "Five", "Answer",
            "Checkpoint", "DeathZone", "Projectile", "Boss", "GameUI"
        };
        foreach (string n in required) Prefab(n);

        if (missing.Count > 0)
        {
            EditorUtility.DisplayDialog(
                "Не хватает префабов",
                "Создайте их по docs/02-prefabs-scenes.md и положите в Assets/Prefabs:\n\n"
                + string.Join(", ", missing),
                "Понятно");
            return false;
        }
        return true;
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
}
