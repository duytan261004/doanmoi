using UnityEngine;

// Hiệu ứng nổ ngắn (3 khung hình). Dùng: Hieuung.No(vị trí, kích thước)
public class Hieuung : MonoBehaviour
{
    Sprite[] khung = new Sprite[3];
    SpriteRenderer sr;
    float t = 0f;

    public static void No(Vector3 pos, float size)
    {
        var go = new GameObject("No");
        go.transform.position = pos;
        go.transform.localScale = new Vector3(size, size, 1f);

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 10;

        var h = go.AddComponent<Hieuung>();
        for (int i = 0; i < 3; i++)
            h.khung[i] = Resources.Load<Sprite>("Sprites/no_" + i);
        h.sr = sr;

        if (h.khung[0] == null) { Destroy(go); return; }
        sr.sprite = h.khung[0];
    }

    void Update()
    {
        t += Time.deltaTime;
        int i = (int)(t / 0.09f);
        if (i >= khung.Length) { Destroy(gameObject); return; }
        sr.sprite = khung[i];
    }
}
