using UnityEngine;

// Quái vật: có thể đi tuần, có thể bắn người chơi, có thể là boss.
// Gắn vào đối tượng có tag "Enemy" (có BoxCollider2D tick Is Trigger)
public class Enemy : MonoBehaviour
{
    public int hp = 1;            // máu
    public int diem = 100;        // điểm khi bị hạ
    public bool laBoss = false;   // hạ boss thì qua màn
    public float speed = 0f;      // tốc độ đi tuần (0 = đứng yên)
    public float range = 2f;      // đi xa bao nhiêu mỗi bên
    public bool ban = false;      // có bắn người chơi không
    public float chuKyBan = 2f;   // bao nhiêu giây bắn 1 lần
    public string tenSprite = ""; // tên ảnh: nạp tenSprite_0 và tenSprite_1

    float startX;
    float timer = 0f;
    float hienBan = 0f;           // đang hiện khung hình bắn đến thời điểm này
    float animTimer = 0f;
    int dir = 1;
    bool chet = false;
    SpriteRenderer sr;
    BoxCollider2D col;
    Sprite sp0, sp1;

    void Start()
    {
        startX = transform.position.x;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();

        if (tenSprite != "")
        {
            sp0 = Resources.Load<Sprite>("Sprites/" + tenSprite + "_0");
            sp1 = Resources.Load<Sprite>("Sprites/" + tenSprite + "_1");
        }

        if (laBoss)
        {
            GameManager.Instance.bossMax = hp;
            GameManager.Instance.bossHp = hp;
        }
    }

    // Quái chỉ hoạt động khi người chơi ở gần
    bool GanNguoiChoi()
    {
        PlayerController p = GameManager.Instance.player;
        return p != null && Mathf.Abs(p.transform.position.x - transform.position.x) < 14f;
    }

    void Update()
    {
        if (!GanNguoiChoi()) return;

        // Đi tuần qua lại
        if (speed > 0f)
        {
            transform.position += new Vector3(dir * speed * Time.deltaTime, 0f, 0f);
            if (transform.position.x > startX + range) dir = -1;
            else if (transform.position.x < startX - range) dir = 1;
        }

        // Bắn về phía người chơi
        if (ban)
        {
            timer += Time.deltaTime;
            if (timer >= chuKyBan)
            {
                timer = 0f;
                hienBan = Time.time + 0.2f;
                Vector2 d = GameManager.Instance.player.transform.position - transform.position;
                float lech = col.size.x * 0.5f + 0.3f;
                float cao = laBoss ? 0f : 0.1f;
                Vector3 viTri = transform.position + new Vector3(Mathf.Sign(d.x) * lech, cao, 0f);
                Bullet.Ban(viTri, d, false);
            }
        }

        CapNhatHinh();
    }

    // Chọn khung hình và hướng nhìn
    void CapNhatHinh()
    {
        if (sp0 == null) return;

        Sprite hinh = sp0;
        if (ban)
        {
            // quái bắn: đổi khung hình khi vừa bắn
            if (Time.time < hienBan && sp1 != null) hinh = sp1;
        }
        else if (speed > 0f)
        {
            // quái đi tuần: đổi khung hình để thành bước chân
            animTimer += Time.deltaTime;
            if (((int)(animTimer / 0.25f)) % 2 == 1 && sp1 != null) hinh = sp1;
        }
        sr.sprite = hinh;

        PlayerController p = GameManager.Instance.player;
        if (ban && p != null) sr.flipX = p.transform.position.x < transform.position.x;
        else sr.flipX = dir < 0;
    }

    // Bị trúng đạn
    public void TakeDamage(int satThuong)
    {
        if (chet) return;
        hp -= satThuong;

        if (laBoss) GameManager.Instance.bossHp = Mathf.Max(hp, 0);

        if (hp <= 0)
        {
            chet = true;
            Hieuung.No(transform.position, laBoss ? 3f : 1.2f);
            GameManager.Instance.AddScore(diem);
            if (laBoss) GameManager.Instance.Win();
            Destroy(gameObject);
            return;
        }

        // Ngả đỏ một chút khi bị bắn trúng
        sr.color = new Color(1f, 0.45f, 0.45f);
        Invoke("KhoiPhucMau", 0.07f);
    }

    void KhoiPhucMau()
    {
        sr.color = Color.white;
    }
}
