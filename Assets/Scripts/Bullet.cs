using UnityEngine;

// Viên đạn (của người chơi hoặc của quái). Được tạo bằng code: Bullet.Ban(...)
public class Bullet : MonoBehaviour
{
    public bool ofPlayer;          // true = đạn của người chơi
    public Vector2 dir;            // hướng bay
    public float speed = 14f;

    static Sprite sprite;

    // Hình vuông trắng tạo bằng code (dùng khi thiếu ảnh)
    public static Sprite HinhVuong()
    {
        if (sprite == null)
        {
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }
        return sprite;
    }

    // Bắn 1 viên đạn từ vị trí pos theo hướng dir
    public static void Ban(Vector3 pos, Vector2 dir, bool ofPlayer)
    {
        var go = new GameObject(ofPlayer ? "DanTa" : "DanDich");
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

        var sr = go.AddComponent<SpriteRenderer>();
        Sprite sp = Resources.Load<Sprite>(ofPlayer ? "Sprites/dan_ta" : "Sprites/dan_dich");
        if (sp != null)
        {
            sr.sprite = sp;
            go.transform.localScale = new Vector3(1.2f, 1.2f, 1f);
        }
        else
        {
            sr.sprite = HinhVuong();
            sr.color = ofPlayer ? Color.yellow : new Color(1f, 0.4f, 0.1f);
            go.transform.localScale = new Vector3(0.35f, 0.35f, 1f);
        }
        sr.sortingOrder = 8;

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        var b = go.AddComponent<Bullet>();
        b.dir = dir.normalized;
        b.ofPlayer = ofPlayer;

        Destroy(go, 3f);   // tự biến mất sau 3 giây
    }

    void Update()
    {
        transform.position += (Vector3)(dir * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Đạn nào cũng biến mất khi trúng đất
        if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
            return;
        }

        if (ofPlayer)
        {
            if (other.CompareTag("Enemy"))
            {
                Enemy e = other.GetComponent<Enemy>();
                if (e != null) e.TakeDamage(1);
                Destroy(gameObject);
            }
        }
        else
        {
            if (other.CompareTag("Player"))
            {
                GameManager.Instance.Lose();
                Destroy(gameObject);
            }
        }
    }
}
