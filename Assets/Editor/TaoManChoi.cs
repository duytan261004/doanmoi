using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menu: Tools > Tạo màn chơi  -> tự nhập ảnh và dựng 3 màn kiểu Contra chỉ bằng 1 click
public static class TaoManChoi
{
    static int man;   // màn đang dựng (1, 2, 3)

    [MenuItem("Tools/Tạo màn chơi")]
    public static void Tao()
    {
        NhapAnh();
        TaoTag("Ground");
        TaoTag("Enemy");
        Directory.CreateDirectory("Assets/Scenes");

        var ds = new List<EditorBuildSettingsScene>();
        for (int i = 1; i <= 3; i++)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            man = i;
            DungMan(i);
            string path = "Assets/Scenes/Contra" + i + ".unity";
            EditorSceneManager.SaveScene(scene, path);
            ds.Add(new EditorBuildSettingsScene(path, true));
        }
        EditorBuildSettings.scenes = ds.ToArray();
        EditorSceneManager.OpenScene("Assets/Scenes/Contra1.unity");

        // Bật cả 2 kiểu nhập phím để dùng Input.GetAxis
        var ps = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        var prop = ps.FindProperty("activeInputHandler");
        if (prop != null && prop.intValue != 2)
        {
            prop.intValue = 2;
            ps.ApplyModifiedProperties();
        }

        Debug.Log("Đã tạo xong 3 màn! Mở Assets/Scenes/Contra1 rồi bấm Play.");
    }

    // ----- Cài đặt cách Unity đọc các ảnh trong Resources/Sprites -----
    static void NhapAnh()
    {
        string thuMuc = "Assets/Resources/Sprites";
        if (!Directory.Exists(thuMuc))
        {
            Debug.LogError("Không thấy thư mục " + thuMuc + ". Hãy chép đủ thư mục Assets của đồ án.");
            return;
        }
        foreach (string file in Directory.GetFiles(thuMuc, "*.png"))
        {
            string path = file.Replace("\\", "/");
            AssetDatabase.ImportAsset(path);
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) continue;

            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;

            var s = new TextureImporterSettings();
            imp.ReadTextureSettings(s);
            s.spritePixelsPerUnit = 16f;                       // 16 điểm ảnh = 1 đơn vị
            s.spriteMeshType = SpriteMeshType.FullRect;        // cần để lát gạch (Tiled)
            s.spriteAlignment = (int)SpriteAlignment.Center;
            s.filterMode = Path.GetFileName(path).StartsWith("sky") ? FilterMode.Bilinear : FilterMode.Point;
            s.mipmapEnabled = false;
            s.alphaIsTransparency = true;
            imp.SetTextureSettings(s);
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
        }
        AssetDatabase.Refresh();
    }

    static Sprite Sp(string ten)
    {
        return Resources.Load<Sprite>("Sprites/" + ten);
    }

    // ----- Dựng một màn -----
    static void DungMan(int so)
    {
        // Camera (màu nền = màu chân trời)
        Color[] chanTroi = { new Color(0.75f, 0.9f, 0.98f), new Color(0.98f, 0.65f, 0.33f), new Color(0.27f, 0.14f, 0.4f) };
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = chanTroi[so - 1];
        camGo.AddComponent<AudioListener>();
        camGo.transform.position = new Vector3(0, 0, -10);

        // Phong cảnh nhiều lớp (lớp xa trôi chậm, lớp gần trôi nhanh hơn)
        var troi = Lop("sky_" + so, 1f, 0f, -20, 0f, camGo.transform);
        if (troi != null) troi.transform.localScale = new Vector3(480f, 1f, 1f);
        Lop("cloud_" + so, 0.15f, 3.5f, -19, 200f, camGo.transform);
        Lop("far_" + so, 0.3f, -1f, -18, 200f, camGo.transform);
        Lop("near_" + so, 0.6f, -1.5f, -17, 200f, camGo.transform);

        // Nhân vật
        var player = NhanVat("Player", "nv_idle", -6f, -2.2f, new Vector2(0.7f, 1.5f), "Player", 5, false);
        var rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        player.AddComponent<PlayerController>().cam = camGo.transform;

        // Bức tường chắn bên trái, không cho đi lùi ra ngoài
        Tile("Tuong", -10.5f, 0f, 1f, 20f, "tuong", "Untagged", 1, true);

        if (so == 1)
        {
            Dat(4f, 28f); Dat(36f, 30f); Dat(70f, 32f);
            Be(8f, -1.5f, 3f);
            LinhDi(6f, 3f); LinhDi(12f, 2f); LinhBan(8f, -1.25f);
            LinhBan(24f, -3f); LinhDi(30f, 3f);
            LinhBan(40f, -3f); LinhBan(46f, -3f);
            LinhDi(60f, 3f);
            Boss(78f, 15, 1.5f);
        }
        else if (so == 2)
        {
            Dat(6f, 32f); Dat(33f, 16f); Dat(55f, 22f); Dat(87f, 36f);
            Be(33f, -1.5f, 3f); Be(55f, -1.5f, 4f);
            LinhDi(5f, 3f); LinhBan(10f, -3f); LinhDi(16f, 3f); LinhBan(19f, -3f);
            LinhBan(28f, -3f); LinhDi(37f, 2f); LinhBan(33f, -1.25f);
            LinhDi(48f, 2f); LinhBan(52f, -3f); LinhDi(58f, 3f); LinhBan(62f, -3f); LinhBan(55f, -1.25f);
            LinhDi(75f, 3f);
            Boss(95f, 25, 1.2f);
        }
        else
        {
            Dat(0f, 20f); Dat(17f, 8f); Dat(30f, 12f); Dat(47f, 16f); Dat(76.5f, 37f);
            Be(50f, -1.5f, 3f);
            LinhDi(4f, 3f); LinhBan(8f, -3f);
            LinhBan(19f, -3f);
            LinhBan(26f, -3f); LinhDi(31f, 2f); LinhBan(34f, -3f);
            LinhDi(42f, 2f); LinhBan(46f, -3f); LinhBan(50f, -1.25f); LinhDi(52f, 1.5f);
            LinhDi(64f, 3f); LinhBan(70f, -3f); LinhDi(75f, 3f);
            Boss(86f, 40, 0.9f);
        }

        new GameObject("GameManager").AddComponent<GameManager>();
    }

    // ----- Các hàm dựng nhanh -----

    // Một lớp phong cảnh lặp ngang (rong > 0) hoặc kéo dãn (rong = 0, dùng cho bầu trời)
    static GameObject Lop(string ten, float heSo, float y, int order, float rong, Transform cam)
    {
        Sprite s = Sp(ten);
        if (s == null) return null;
        var go = new GameObject("Lop_" + ten);
        go.transform.position = new Vector3(0f, y, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = s;
        sr.sortingOrder = order;
        if (rong > 0f)
        {
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(rong, s.bounds.size.y);
        }
        var p = go.AddComponent<ParallaxLayer>();
        p.cam = cam;
        p.heSo = heSo;
        return go;
    }

    // Khối lát gạch (đất, bệ, tường). w, h tính bằng đơn vị
    static GameObject Tile(string ten, float x, float y, float w, float h,
                           string sprite, string tag, int order, bool coVaCham)
    {
        var go = new GameObject(ten);
        go.transform.position = new Vector3(x, y, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Sp(sprite);
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = new Vector2(w, h);
        sr.sortingOrder = order;
        go.tag = tag;
        if (coVaCham)
        {
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(w, h);
            col.offset = Vector2.zero;
        }
        return go;
    }

    static GameObject NhanVat(string ten, string sprite, float x, float y,
                              Vector2 kichThuocVaCham, string tag, int order, bool trigger)
    {
        var go = new GameObject(ten);
        go.transform.position = new Vector3(x, y, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Sp(sprite);
        sr.sortingOrder = order;
        var col = go.AddComponent<BoxCollider2D>();
        col.size = kichThuocVaCham;
        col.isTrigger = trigger;
        go.tag = tag;
        return go;
    }

    // Đất dày 1 đơn vị, phía dưới có lớp đất lấp đầy cho đến đáy
    static void Dat(float x, float rong)
    {
        Tile("Dat", x, -3.5f, rong, 1f, "ground_" + man, "Ground", 1, true);
        Tile("DatDuoi", x, -7f, rong, 6f, "fill_" + man, "Untagged", 0, false);
    }

    static void Be(float x, float y, float rong)
    {
        Tile("Be", x, y, rong, 0.5f, "plat_" + man, "Ground", 2, true);
    }

    // Lính đi tuần: 1 máu, chạm vào là mất mạng
    static void LinhDi(float x, float range)
    {
        var go = NhanVat("LinhDi", "linh_0", x, -2.25f, new Vector2(0.7f, 1.5f), "Enemy", 4, true);
        var e = go.AddComponent<Enemy>();
        e.hp = 1; e.diem = 100; e.speed = 2f; e.range = range;
        e.tenSprite = "linh";
    }

    // Lính bắn: đứng yên, 2 máu, bắn về phía người chơi. matDat = độ cao mặt đất/bệ nó đứng
    static void LinhBan(float x, float matDat)
    {
        var go = NhanVat("LinhBan", "linhban_0", x, matDat + 0.75f, new Vector2(0.7f, 1.5f), "Enemy", 4, true);
        var e = go.AddComponent<Enemy>();
        e.hp = 2; e.diem = 200; e.ban = true; e.chuKyBan = 2f;
        e.tenSprite = "linhban";
    }

    // Boss cuối màn: máu nhiều, đi qua đi lại và bắn liên tục. Hạ boss = qua màn
    static void Boss(float x, int hp, float chuKy)
    {
        var go = NhanVat("Boss", "boss" + man + "_0", x, -1.5f, new Vector2(2.2f, 3f), "Enemy", 4, true);
        var e = go.AddComponent<Enemy>();
        e.laBoss = true; e.hp = hp; e.diem = 1000;
        e.speed = 2f; e.range = 3f; e.ban = true; e.chuKyBan = chuKy;
        e.tenSprite = "boss" + man;
    }

    static void TaoTag(string tag)
    {
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tags = tm.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tm.ApplyModifiedProperties();
    }
}
