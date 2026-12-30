using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Trainer tool: Tools > Shooter Workshop > Build Final Game
// Creates the prefabs and the finished scene from scratch.
// Needs the free POLYGON Starter Pack by Synty in the project.
public static class WorkshopBuilder
{
    const string Root = "Assets/ShooterWorkshop/";
    public const string ScenePath = Root + "Scenes/ShooterFinal.unity";

    static readonly Color Navy = Hex("1D2B44");
    static readonly Color Red = Hex("FF5A4F");
    static Font font;

    [MenuItem("Tools/Shooter Workshop/Build Final Game")]
    public static void BuildFinalGame()
    {
        if (EditorApplication.isPlaying) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        foreach (string name in new[] { "Panel", "Button", "Bar", "Heart", "Crosshair", "EnemyIcon", "Text_Title", "Text_Win", "Text_Lose", "Text_Play", "Text_Again", "Text_Retry", "Text_Controls" }) ImportSprite(name);
        font = AssetDatabase.LoadAssetAtPath<Font>(Root + "UI/LilitaOne.ttf");

        GameObject bullet = MakeBullet();
        GameObject[] enemies =
        {
            MakeEnemy("Enemy_Cop", "SM_Bean_Cop_01"),
            MakeEnemy("Enemy_Red", "SM_Bean_Female_01"),
            MakeEnemy("Enemy_Glasses", "SM_Bean_Town_Female_01")
        };

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Object.DestroyImmediate(Camera.main.gameObject);
        Light sun = Object.FindAnyObjectByType<Light>();
        sun.transform.rotation = Quaternion.Euler(48, -35, 0);
        sun.color = Hex("FFF1D6");
        sun.intensity = 1.6f;
        sun.shadows = LightShadows.Soft;

        BuildMap();
        GameObject hero = MakeHero(bullet);
        EnemySpawner spawner = MakeSpawner(enemies);
        MakeUI(hero, spawner);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuildList();
        AssetDatabase.SaveAssets();
        Debug.Log("Shooter Workshop: final game is ready. Press Play!");
    }

    static void AddSceneToBuildList()
    {
        List<EditorBuildSettingsScene> scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
        scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    // ---------- characters ----------

    static GameObject MakeHero(GameObject bullet)
    {
        GameObject hero = new GameObject("Hero");
        hero.tag = "Player";
        hero.transform.position = new Vector3(0, 0, -12);
        CharacterController controller = AddController(hero);

        Synty("SM_Bean_Cowboy_01", hero.transform, Vector3.zero, 0);

        // "Aim" tilts up and down. The gun, the fire point and the camera tilt with it
        Transform aim = new GameObject("Aim").transform;
        aim.SetParent(hero.transform, false);
        aim.localPosition = new Vector3(0, 1.1f, 0);
        aim.gameObject.AddComponent<AimUpDown>();

        GameObject gun = Synty("SM_Wep_Watergun_02", aim, new Vector3(1.0f, -0.25f, 0.35f), 0);
        gun.transform.localScale = Vector3.one * 2f;
        // The gun is only for looks, so it must not bump into things
        foreach (Collider c in gun.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);

        Transform firePoint = new GameObject("FirePoint").transform;
        firePoint.SetParent(aim, false);
        firePoint.localPosition = new Vector3(0, 0, 1f);

        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(aim, false);
        cameraObject.transform.localPosition = new Vector3(0, 2.2f, -5f);
        cameraObject.transform.localRotation = Quaternion.Euler(10, 0, 0);

        PlayerMovement movement = hero.AddComponent<PlayerMovement>();
        movement.controller = controller;
        PlayerShooting shooting = hero.AddComponent<PlayerShooting>();
        shooting.bulletPrefab = bullet;
        shooting.firePoint = firePoint;

        Health health = hero.AddComponent<Health>();
        health.maxHealth = 100;
        health.currentHealth = 100;
        health.isPlayer = true;
        return hero;
    }

    static GameObject MakeEnemy(string name, string model)
    {
        GameObject enemy = new GameObject(name);
        CharacterController controller = AddController(enemy);
        Synty(model, enemy.transform, Vector3.zero, 0);
        enemy.AddComponent<Health>().maxHealth = 3;
        enemy.AddComponent<EnemyChase>().controller = controller;
        return SavePrefab(enemy);
    }

    static GameObject MakeBullet()
    {
        GameObject bullet = new GameObject("Bullet");
        Shape(PrimitiveType.Sphere, "Ball", bullet.transform, Vector3.zero, new Vector3(0.28f, 0.28f, 0.55f), "BulletWater", "35C8FF");
        SphereCollider trigger = bullet.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 0.2f;
        Rigidbody body = bullet.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        bullet.AddComponent<Bullet>();
        return SavePrefab(bullet);
    }

    static CharacterController AddController(GameObject target)
    {
        CharacterController controller = target.AddComponent<CharacterController>();
        controller.center = new Vector3(0, 1, 0);
        controller.height = 2;
        controller.radius = 0.5f;
        return controller;
    }

    static GameObject SavePrefab(GameObject source)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(source, Root + "Prefabs/" + source.name + ".prefab");
        Object.DestroyImmediate(source);
        return prefab;
    }

    // ---------- map ----------

    const float Edge = 40;

    static void BuildMap()
    {
        Transform map = new GameObject("Map").transform;
        Streets(Group(map, "Streets"));
        Homes(Group(map, "Homes"));
        Shops(Group(map, "Shops"));
        CarPark(Group(map, "CarPark"));
        Park(Group(map, "Park"));
        Surroundings(Group(map, "Surroundings"));
    }

    static void Streets(Transform map)
    {
        Solid("Ground", map, new Vector3(0, -0.5f, 0), new Vector3(220, 1, 220), "Grass", "9DB45A");
        Solid("Road", map, new Vector3(0, -0.48f, 0), new Vector3(10, 1, 2 * Edge), "Road", "5B6270");
        Solid("Road", map, new Vector3(0, -0.47f, 6), new Vector3(2 * Edge, 1, 10), "Road", "5B6270");

        for (float i = -38; i <= 38; i += 4)
        {
            if (i < -5 || i > 17) Flat("RoadLine", map, i * Vector3.forward, 0.25f, 1.8f, "RoadLine", "F4F1E6");
            if (Mathf.Abs(i) > 11) Flat("RoadLine", map, new Vector3(i, 0, 6), 1.8f, 0.25f, "RoadLine", "F4F1E6");
        }
        for (float i = -4; i <= 4; i += 1.6f)
        {
            Flat("Crosswalk", map, new Vector3(i, 0, -2.2f), 0.8f, 2.4f, "RoadLine", "F4F1E6");
            Flat("Crosswalk", map, new Vector3(i, 0, 14.2f), 0.8f, 2.4f, "RoadLine", "F4F1E6");
            Flat("Crosswalk", map, new Vector3(-8.2f, 0, 6 + i), 2.4f, 0.8f, "RoadLine", "F4F1E6");
            Flat("Crosswalk", map, new Vector3(8.2f, 0, 6 + i), 2.4f, 0.8f, "RoadLine", "F4F1E6");
        }

        foreach (int side in new[] { -1, 1 })
        {
            Solid("Sidewalk", map, new Vector3(side * 6.25f, 0, -19.5f), new Vector3(2.5f, 0.3f, 41), "Sidewalk", "C9C5BB");
            Solid("Sidewalk", map, new Vector3(side * 6.25f, 0, 25.5f), new Vector3(2.5f, 0.3f, 29), "Sidewalk", "C9C5BB");
            Solid("Sidewalk", map, new Vector3(side * 23.75f, 0, -0.25f), new Vector3(32.5f, 0.3f, 2.5f), "Sidewalk", "C9C5BB");
            Solid("Sidewalk", map, new Vector3(side * 23.75f, 0, 12.25f), new Vector3(32.5f, 0.3f, 2.5f), "Sidewalk", "C9C5BB");
            foreach (float z in new[] { -34f, -22f, -10f, 22f, 34f }) StreetLight(map, new Vector3(side * 6.9f, 0.15f, z), side * -90);
            foreach (float x in new[] { 17f, 31f }) StreetLight(map, new Vector3(side * x, 0.15f, 12.9f), 180);
        }

        // Roundabout with a statue
        Cylinder("Island", map, new Vector3(0, 0.15f, 6), 5.4f, 0.3f, "Sidewalk", "C9C5BB");
        Cylinder("IslandGrass", map, new Vector3(0, 0.2f, 6), 4.6f, 0.3f, "Grass", "9DB45A");
        GameObject plinth = Synty("SM_Gen_Prop_Plinth_02", map, new Vector3(0, 0.35f, 6), 0);
        plinth.transform.localScale = new Vector3(2, 2, 2);
        GameObject statue = Synty("SM_Gen_Prop_Statue_05", map, new Vector3(0, 1.65f, 6), 180);
        statue.transform.localScale = Vector3.one * 1.3f;
        Wall(map, new Vector3(0, 3, 6), new Vector3(1.4f, 5, 1.4f));
        for (int i = 0; i < 8; i++)
            Synty(i % 2 == 0 ? "SM_Gen_Env_Flowers_01" : "SM_Gen_Env_Flowers_04", map, new Vector3(0, 0.35f, 6) + Quaternion.Euler(0, i * 45, 0) * Vector3.forward * 1.7f, i * 50);

        Synty("SM_Gen_Prop_Manhole_01", map, new Vector3(2.2f, 0.02f, -8), 0);
        Synty("SM_Gen_Prop_Manhole_01", map, new Vector3(-16, 0.04f, 4), 40);

        // Road blocks at the four ends of the streets
        RoadBlock(map, new Vector3(0, 0, 38.5f), 0);
        RoadBlock(map, new Vector3(0, 0, -38.5f), 0);
        RoadBlock(map, new Vector3(38.5f, 0, 6), 90);
        RoadBlock(map, new Vector3(-38.5f, 0, 6), 90);

        Place("SM_PolygonCity_Veh_Car_Small_01", map, 3.4f, -19, 0, 1);
        Place("SM_PolygonCity_Veh_Car_Small_01", map, -3.4f, 21, 178, 3);
        Place("SM_PolygonCity_Veh_Car_Small_01", map, -22, 9.4f, 92, 2);
        Place("SM_PolygonCity_Veh_Car_Small_01", map, 25, 2.6f, -88, 4);
    }

    static void Homes(Transform map)
    {
        Place("SM_PolygonApocalypse_Bld_House_01", map, -18, 24, 180, 2);
        Place("SM_PolygonApocalypse_Bld_House_01", map, -33, 27, 90, 4);
        foreach (float x in new[] { -37f, -33f, -29f, -13.5f, -10.5f }) Bush(map, x, 15.4f, 0.7f);
        foreach (float z in new[] { 19f, 23f, 31f, 35f }) Bush(map, -9.2f, z, 0.7f);
        Tree(map, "SM_Gen_Env_Tree_01", -25, 34, 0.9f);
        Tree(map, "SM_Gen_Env_Tree_03", -12, 35, 1);
        Tree(map, "SM_Generic_Tree_03", -26, 17, 1.5f);
        Synty("SM_Gen_Prop_Table_01", map, new Vector3(-17, 0, 35), 10);
        Synty("SM_Gen_Prop_Chair_01", map, new Vector3(-16.6f, 0, 36.2f), 190);
        Synty("SM_Gen_Prop_Chair_01", map, new Vector3(-17.6f, 0, 33.7f), 15);
        foreach (float x in new[] { -22f, -20.6f, -15f }) Synty("SM_Gen_Prop_Pot_01", map, new Vector3(x, 0, 16.3f), x * 20).transform.localScale = Vector3.one * 1.4f;
        Flowers(map, new Vector3(-31, 0, 17), 5);
    }

    static void Shops(Transform map)
    {
        Place("SM_Gen_Bld_Background_01", map, 13.5f, 18.6f, 180, 1);
        Place("SM_Gen_Bld_Background_01", map, 23, 18.6f, 180, 1);
        Place("SM_Gen_Bld_Background_04", map, 33, 17.5f, 180, 1);
        Place("SM_Gen_Bld_Background_08", map, 17, 34, 180, 1);
        Place("SM_Gen_Bld_Background_04", map, 32, 33, 90, 1);

        // The alley behind the shops
        Synty("SM_Gen_Prop_Cardboard_Box_Preset_01", map, new Vector3(11, 0, 24), 20);
        Synty("SM_Gen_Prop_Crate_Preset_01", map, new Vector3(22, 0, 24.5f), 90);
        Synty("SM_Gen_Prop_Barrel_Metal_01", map, new Vector3(28.5f, 0, 22), 0);
        Synty("SM_Gen_Prop_Barrel_Metal_01", map, new Vector3(29.3f, 0, 22.5f), 70);

        // In front of the shops
        Synty("SM_Gen_Prop_Crate_Preset_01", map, new Vector3(18.6f, 0, 15.6f), 180);
        Synty("SM_Gen_Prop_Barrel_Wood_01", map, new Vector3(28.6f, 0, 14.5f), 0);
        Synty("SM_Gen_Prop_Cardboard_Box_Preset_01", map, new Vector3(37.8f, 0, 15.2f), -15);

        Synty("SM_Gen_Prop_Aircon_Roof_01", map, new Vector3(14.5f, 8.2f, 20.5f), 0).transform.localScale = Vector3.one * 1.4f;
        Synty("SM_Gen_Prop_Aircon_Roof_01", map, new Vector3(24, 8.2f, 20.5f), 90).transform.localScale = Vector3.one * 1.4f;
    }

    static void CarPark(Transform map)
    {
        Solid("CarPark", map, new Vector3(20, -0.46f, -11), new Vector3(22, 1, 17), "Road", "5B6270");
        for (float x = 11; x <= 29; x += 3.6f) Flat("ParkingLine", map, new Vector3(x, 0.03f, -16), 0.15f, 5, "RoadLine", "F4F1E6");
        Place("SM_PolygonCity_Veh_Car_Small_01", map, 12.8f, -16, 0, 2);
        Place("SM_PolygonCity_Veh_Car_Small_01", map, 20, -16.3f, 180, 1);
        Place("SM_PolygonCity_Veh_Car_Small_01", map, 23.6f, -15.8f, 2, 4);
        Place("SM_PolygonPrototype_Prop_Cone_01", map, 10.5f, -4, 0, 2);
        Place("SM_PolygonPrototype_Prop_Cone_01", map, 10.5f, -6, 0, 2);

        // Storage yard
        Container(map, new Vector3(34, 0, -9), 0, 3);
        Container(map, new Vector3(34, 0, -17), 0, 1);
        Container(map, new Vector3(33, 2.6f, -13), 90, 2);
        Container(map, new Vector3(15, 0, -30), 70, 4);
        Crates(map, 27, -26, 2);
        Crates(map, 11, -24, 3);
        Crates(map, 34, -30, 4);
        foreach (Vector3 p in new[] { new Vector3(21, 0, -33), new Vector3(21.8f, 0, -32.4f), new Vector3(21.2f, 0, -31.9f), new Vector3(30, 0, -22), new Vector3(30.8f, 0, -22.4f) })
            Synty("SM_Gen_Prop_Barrel_Metal_01", map, p, p.x * 90);
        for (int i = 0; i < 4; i++) Synty("SM_Gen_Prop_Sack_Stack_01", map, new Vector3(12 + i * 0.95f, 0, -9.5f), i * 12);
        Synty("SM_Gen_Prop_Crate_Preset_01", map, new Vector3(26, 0, -6), 35);
        Tree(map, "SM_Gen_Env_Tree_02", 37, -36, 0.9f);
        Tree(map, "SM_Generic_Tree_04", 26, -36, 1.6f);
    }

    static void Park(Transform map)
    {
        Flat("Path", map, new Vector3(-22, -0.02f, -15), 30, 2.6f, "Path", "D8C79A");
        Flat("Path", map, new Vector3(-22, -0.01f, -18), 2.6f, 34, "Path", "D8C79A");
        Cylinder("Plaza", map, new Vector3(-22, 0, -15), 9, 0.08f, "Path", "D8C79A");
        GameObject plinth = Synty("SM_Gen_Prop_Plinth_01", map, new Vector3(-22, 0.05f, -15), 0);
        plinth.transform.localScale = Vector3.one * 3;
        Synty("SM_Gen_Env_Tree_01", map, new Vector3(-22, 0.8f, -15), 0).transform.localScale = Vector3.one * 0.8f;

        Place("SM_PolygonApocalypse_Bld_House_01", map, -32, -31, 90, 3);
        Tree(map, "SM_Gen_Env_Tree_01", -12, -7, 0.9f);
        Tree(map, "SM_Gen_Env_Tree_02", -34, -7, 1);
        Tree(map, "SM_Gen_Env_Tree_03", -31, -19, 1);
        Tree(map, "SM_Gen_Env_Tree_01", -13, -25, 1);
        Tree(map, "SM_Gen_Env_Tree_02", -17, -34, 0.9f);
        Tree(map, "SM_Generic_Tree_02", -37, -14, 1.7f);
        Tree(map, "SM_Generic_Tree_02", -11, -36, 1.7f);
        Synty("SM_Gen_Env_Rock_01", map, new Vector3(-14, 0, -11), 30);
        Synty("SM_Gen_Env_Rock_04", map, new Vector3(-29, 0, -10), 120);
        Synty("SM_Gen_Env_Rock_07", map, new Vector3(-15, 0, -30), 70);
        Synty("SM_Gen_Env_Log_01", map, new Vector3(-27, 0.5f, -22), 60);
        Synty("SM_Gen_Env_Stump_01", map, new Vector3(-17, 0, -20), 0);
        Bush(map, -17, -6, 0.9f); Bush(map, -27, -5, 0.8f); Bush(map, -36, -22, 1); Bush(map, -10.5f, -18, 0.8f); Bush(map, -25, -36, 1);
        Flowers(map, new Vector3(-18.5f, 0, -11), 6);
        Flowers(map, new Vector3(-26, 0, -18.5f), 6);
        foreach (float x in new[] { -18f, -26f }) Synty("SM_Gen_Prop_Table_01", map, new Vector3(x, 0, -15 + (x + 22) * 0.6f), 90);
        for (int i = 0; i < 14; i++)
            Synty("SM_Gen_Env_Grass_Tall_01", map, new Vector3(-10 - i * 7 % 28, 0, -4.5f - i * 11 % 33), i * 70);
    }

    static void Surroundings(Transform map)
    {
        // Invisible walls so nobody walks out of the map, with bushes to show the edge
        foreach (int side in new[] { -1, 1 })
        {
            Wall(map, new Vector3(side * (Edge + 0.5f), 10, 0), new Vector3(1, 20, 2 * Edge + 2));
            Wall(map, new Vector3(0, 10, side * (Edge + 0.5f)), new Vector3(2 * Edge + 2, 20, 1));
            for (float i = -38; i <= 38; i += 5)
            {
                if (Mathf.Abs(i) > 6) Synty("SM_Gen_Env_Bush_Large_01", map, new Vector3(i, 0, side * (Edge + 3)), i * 37);
                if (Mathf.Abs(i - 6) > 6) Synty("SM_Gen_Env_Bush_Large_03", map, new Vector3(side * (Edge + 3), 0, i), i * 53);
            }
        }
        for (int i = 0; i < 12; i++)
            Synty("SM_Gen_Env_Tree_0" + (i % 3 + 1), map, Quaternion.Euler(0, i * 30 + 12, 0) * new Vector3(0, 0, 60), i * 40).transform.localScale = Vector3.one * 1.2f;
        for (int i = 0; i < 18; i++)
        {
            float angle = i * 20f;
            GameObject mountain = Synty("SM_Generic_Mountains_Grass_02", map, Quaternion.Euler(0, angle, 0) * new Vector3(0, -0.3f, 78 + i % 3 * 6), angle * 3);
            mountain.transform.localScale = Vector3.one * (2.2f + i % 4 * 0.4f);
        }
        Synty("SM_SimpleSky_Dome_01", map, new Vector3(0, -8, 0), 0).transform.localScale = Vector3.one * 7;
        Synty("SM_Generic_CloudRing_01", map, new Vector3(0, 8, 0), 0);
        foreach (Renderer r in map.GetComponentsInChildren<Renderer>())
            if (r.name.Contains("Sky") || r.name.Contains("Cloud")) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    static Transform Group(Transform parent, string name)
    {
        Transform group = new GameObject(name).transform;
        group.SetParent(parent, false);
        return group;
    }

    static void RoadBlock(Transform map, Vector3 position, float turn)
    {
        Quaternion rotation = Quaternion.Euler(0, turn, 0);
        for (float i = -4; i <= 4; i += 1) Synty("SM_Gen_Prop_Sack_Stack_01", map, position + rotation * new Vector3(i, 0.02f, 0), turn + i * 8);
        foreach (float i in new[] { -3f, 0f, 3f }) Paint(Synty("SM_PolygonPrototype_Prop_Cone_01", map, position * 0.96f + rotation * new Vector3(i, 0.02f, 0), 0), 2);
    }

    static void Container(Transform map, Vector3 position, float turn, int palette)
    {
        GameObject box = Synty("SM_PolygonPrototype_Buildings_Block_1x1_01P", map, position, turn);
        box.transform.localScale = new Vector3(6, 2.6f, 2.6f);
        box.transform.localPosition = position + Quaternion.Euler(0, turn, 0) * new Vector3(-3, 0, -1.3f);
        Paint(box, palette);
    }

    static void StreetLight(Transform map, Vector3 position, float turn)
    {
        Transform light = Group(map, "StreetLight");
        light.localPosition = position;
        light.localRotation = Quaternion.Euler(0, turn, 0);
        Solid("Pole", light, new Vector3(0, 2.6f, 0), new Vector3(0.16f, 5.2f, 0.16f), "Metal", "3A4252");
        Shape(PrimitiveType.Cube, "Arm", light, new Vector3(0, 5.1f, 0.8f), new Vector3(0.12f, 0.12f, 1.6f), "Metal", "3A4252");
        Shape(PrimitiveType.Cube, "Lamp", light, new Vector3(0, 5, 1.5f), new Vector3(0.36f, 0.14f, 0.6f), "Lamp", "FFF0B8");
    }

    static void Tree(Transform map, string name, float x, float z, float size)
    {
        GameObject tree = Synty(name, map, new Vector3(x, 0, z), x * 31 + z * 17);
        tree.transform.localScale = Vector3.one * size;
        if (tree.GetComponent<Collider>() == null) Wall(tree.transform, new Vector3(0, 1, 0), new Vector3(0.4f, 2, 0.4f));
    }

    static void Bush(Transform map, float x, float z, float size)
    {
        Synty((int)(x + z) % 2 == 0 ? "SM_Gen_Env_Bush_01" : "SM_Gen_Env_Bush_03", map, new Vector3(x, 0, z), x * 47).transform.localScale = Vector3.one * size;
    }

    static void Flowers(Transform map, Vector3 center, int count)
    {
        for (int i = 0; i < count; i++)
            Synty(i % 2 == 0 ? "SM_Gen_Env_Flowers_01" : "SM_Gen_Env_Flowers_04", map, center + Quaternion.Euler(0, i * 137, 0) * Vector3.forward * (0.5f + i * 0.25f), i * 80);
    }

    static void Flat(string name, Transform map, Vector3 position, float width, float length, string material, string color)
    {
        Shape(PrimitiveType.Cube, name, map, position + Vector3.up * 0.035f, new Vector3(width, 0.02f, length), material, color);
    }

    static void Cylinder(string name, Transform map, Vector3 position, float width, float height, string material, string color)
    {
        GameObject disc = Shape(PrimitiveType.Cylinder, name, map, position, new Vector3(width, height / 2, width), material, color);
        MeshCollider solid = disc.AddComponent<MeshCollider>();
        solid.convex = true;
    }

    static void Crates(Transform map, float x, float z, int palette)
    {
        GameObject big = Synty("SM_PolygonPrototype_Prop_Crate_03", map, new Vector3(x, 0.75f, z), 12);
        big.transform.localScale = Vector3.one * 1.5f;
        Paint(big, palette);
        Paint(Synty("SM_PolygonPrototype_Prop_Crate_03", map, new Vector3(x + 0.15f, 2, z), 35), palette);
        Paint(Synty("SM_PolygonPrototype_Prop_Crate_03", map, new Vector3(x + 1.5f, 0.5f, z + 0.3f), -10), palette);
    }

    static void Wall(Transform parent, Vector3 position, Vector3 size)
    {
        GameObject wall = new GameObject("InvisibleWall");
        wall.transform.SetParent(parent, false);
        wall.transform.localPosition = position;
        wall.AddComponent<BoxCollider>().size = size;
    }

    static EnemySpawner MakeSpawner(GameObject[] enemies)
    {
        GameObject root = new GameObject("EnemySpawner");
        EnemySpawner spawner = root.AddComponent<EnemySpawner>();
        spawner.enemyPrefabs = enemies;
        Vector3[] points =
        {
            new Vector3(0, 0, 34), new Vector3(34, 0, 6), new Vector3(-34, 0, 6), new Vector3(0, 0, -34),
            new Vector3(3, 0, 25), new Vector3(26, 0, 8), new Vector3(-26, 0, 4), new Vector3(-24, 0, -30)
        };
        spawner.spawnPoints = points.Select((p, i) =>
        {
            Transform t = new GameObject("SpawnPoint " + (i + 1)).transform;
            t.SetParent(root.transform, false);
            t.position = p;
            return t;
        }).ToArray();
        return spawner;
    }

    // ---------- Synty POLYGON Starter Pack ----------

    static T FindSynty<T>(string name) where T : Object
    {
        foreach (string guid in AssetDatabase.FindAssets(name, new[] { "Assets/Synty" }))
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
            if (asset != null && asset.name == name && !(asset is GameObject && !AssetDatabase.GetAssetPath(asset).EndsWith(".prefab"))) return asset;
        }
        throw new FileNotFoundException("Import the POLYGON Starter Pack by Synty first. Missing: " + name);
    }

    static GameObject Synty(string name, Transform parent, Vector3 position, float turn)
    {
        GameObject item = (GameObject)PrefabUtility.InstantiatePrefab(FindSynty<GameObject>(name));
        item.transform.SetParent(parent, false);
        item.transform.localPosition = position;
        item.transform.localRotation = Quaternion.Euler(0, turn, 0);
        return item;
    }

    // Puts the middle of the object on (x, z) and picks one of the 4 Synty colour palettes
    static void Place(string name, Transform map, float x, float z, float turn, int palette)
    {
        GameObject item = Synty(name, map, Vector3.zero, turn);
        Renderer[] renderers = item.GetComponentsInChildren<Renderer>();
        Bounds bounds = renderers[0].bounds;
        foreach (Renderer r in renderers) bounds.Encapsulate(r.bounds);
        item.transform.position = new Vector3(x - bounds.center.x, 0, z - bounds.center.z);
        Paint(item, palette);
    }

    static void Paint(GameObject item, int palette)
    {
        Material paint = FindSynty<Material>("PolygonStarter_0" + palette);
        foreach (Renderer r in item.GetComponentsInChildren<Renderer>())
            r.sharedMaterials = r.sharedMaterials.Select(m => m != null && m.name == "PolygonStarter_01" ? paint : m).ToArray();
    }

    // ---------- UI ----------

    static void MakeUI(GameObject hero, EnemySpawner spawner)
    {
        GameObject canvasObject = new GameObject("UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        Transform canvas = canvasObject.transform;
        GameManager manager = new GameObject("GameManager").AddComponent<GameManager>();
        manager.spawner = spawner;
        manager.playerMovement = hero.GetComponent<PlayerMovement>();
        manager.playerShooting = hero.GetComponent<PlayerShooting>();

        manager.aimUpDown = hero.GetComponentInChildren<AimUpDown>();

        // Game screen, right to left: health on the right, enemies left on the left
        RectTransform game = Screen(canvas, "GameScreen", Color.clear);
        Vector2 topLeft = new Vector2(0, 1), topRight = Vector2.one, middle = Vector2.one * 0.5f;
        Picture(game, "BarBack", "Bar", topRight, new Vector2(-330, -80), new Vector2(440, 56), Navy, true);
        Image fill = Picture(game, "BarFill", "Bar", topRight, new Vector2(-330, -80), new Vector2(424, 40), Red, false);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Right;
        Picture(game, "Heart", "Heart", topRight, new Vector2(-100, -80), new Vector2(96, 96), Color.white, false);
        HealthBar bar = game.gameObject.AddComponent<HealthBar>();
        bar.playerHealth = hero.GetComponent<Health>();
        bar.fill = fill;

        Picture(game, "EnemiesBack", "Panel", topLeft, new Vector2(150, -80), new Vector2(210, 100), Navy, true);
        Picture(game, "EnemyIcon", "EnemyIcon", topLeft, new Vector2(205, -80), new Vector2(84, 84), Color.white, false);
        manager.enemiesLeftText = Label(game, "EnemiesLeft", "15", topLeft, new Vector2(115, -80), new Vector2(110, 90), 60, Color.white);

        Image crosshair = Picture(game, "Crosshair", "Crosshair", middle, Vector2.zero, new Vector2(64, 64), Color.white, false);
        Crosshair aim = crosshair.gameObject.AddComponent<Crosshair>();
        aim.firePoint = manager.playerShooting.firePoint;
        aim.playerCamera = hero.GetComponentInChildren<Camera>();

        Color dim = new Color(Navy.r, Navy.g, Navy.b, 0.6f);
        RectTransform start = Screen(canvas, "StartScreen", dim);
        Word(start, "Text_Title", new Vector2(0, 270), 0.95f);
        PlayButton(start, "Text_Play", manager.StartGame);
        Word(start, "Text_Controls", new Vector2(0, -290), 0.95f);

        RectTransform win = Screen(canvas, "WinScreen", dim);
        Word(win, "Text_Win", new Vector2(0, 220), 0.95f);
        PlayButton(win, "Text_Again", manager.PlayAgain);

        RectTransform lose = Screen(canvas, "LoseScreen", dim);
        Word(lose, "Text_Lose", new Vector2(0, 220), 0.95f);
        PlayButton(lose, "Text_Retry", manager.PlayAgain);

        manager.startScreen = start.gameObject;
        manager.gameScreen = game.gameObject;
        manager.winScreen = win.gameObject;
        manager.loseScreen = lose.gameObject;
        game.gameObject.SetActive(false);
        win.gameObject.SetActive(false);
        lose.gameObject.SetActive(false);
    }

    // Arabic words are pictures, because Unity text does not join Arabic letters
    static void Word(Transform parent, string sprite, Vector2 position, float size)
    {
        Image image = Picture(parent, sprite, sprite, Vector2.one * 0.5f, position, Vector2.zero, Color.white, false);
        image.rectTransform.sizeDelta = image.sprite.rect.size * size;
    }

    static RectTransform Screen(Transform canvas, string name, Color color)
    {
        RectTransform rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(canvas, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        if (color.a > 0) rect.gameObject.AddComponent<Image>().color = color;
        return rect;
    }

    static RectTransform Place(GameObject item, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        RectTransform rect = item.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        return rect;
    }

    static Image Picture(Transform parent, string name, string sprite, Vector2 anchor, Vector2 position, Vector2 size, Color color, bool sliced)
    {
        Image image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        Place(image.gameObject, parent, anchor, position, size);
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "UI/" + sprite + ".png");
        image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    static Text Label(Transform parent, string name, string text, Vector2 anchor, Vector2 position, Vector2 size, int fontSize, Color color)
    {
        Text label = new GameObject(name, typeof(Text)).GetComponent<Text>();
        Place(label.gameObject, parent, anchor, position, size);
        label.font = font;
        label.text = text;
        label.fontSize = fontSize;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = color;
        label.raycastTarget = false;
        return label;
    }

    static void PlayButton(Transform parent, string word, UnityEngine.Events.UnityAction action)
    {
        Image image = Picture(parent, "Button", "Button", Vector2.one * 0.5f, new Vector2(0, -60), new Vector2(500, 170), Color.white, true);
        image.raycastTarget = true;
        Button button = image.gameObject.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(button.onClick, action);
        Word(image.transform, word, new Vector2(0, 6), 0.85f);
    }

    // ---------- helpers ----------

    static GameObject Solid(string name, Transform parent, Vector3 position, Vector3 scale, string material, string color)
    {
        GameObject cube = Shape(PrimitiveType.Cube, name, parent, position, scale, material, color);
        cube.AddComponent<BoxCollider>();
        return cube;
    }

    static GameObject Shape(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, string material, string color)
    {
        GameObject shape = GameObject.CreatePrimitive(type);
        Object.DestroyImmediate(shape.GetComponent<Collider>());
        shape.name = name;
        shape.transform.SetParent(parent, false);
        shape.transform.localPosition = position;
        shape.transform.localScale = scale;
        shape.GetComponent<Renderer>().sharedMaterial = GetMaterial(material, color);
        return shape;
    }

    static Material GetMaterial(string name, string color)
    {
        string path = Root + "Materials/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", Hex(color));
        material.SetFloat("_Smoothness", 0.1f);
        return material;
    }

    static void ImportSprite(string name)
    {
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(Root + "UI/" + name + ".png");
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.alphaIsTransparency = true;
        if (name == "Panel") importer.spriteBorder = Vector4.one * 40;
        if (name == "Button") importer.spriteBorder = new Vector4(44, 52, 44, 40);
        if (name == "Bar") importer.spriteBorder = Vector4.one * 24;
        importer.SaveAndReimport();
    }

    static Color Hex(string value)
    {
        ColorUtility.TryParseHtmlString("#" + value, out Color color);
        return color;
    }
}
