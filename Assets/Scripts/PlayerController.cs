using UnityEngine;

// Gắn script này vào nhân vật (Player, tag = Player)
public class PlayerController : MonoBehaviour
{
    public float speed = 6f;       // tốc độ chạy
    public float jumpForce = 12f;  // lực nhảy
    public Transform cam;          // camera đi theo nhân vật (tự gán)

    Rigidbody2D rb;
    SpriteRenderer sr;
    bool onGround;
    Vector3 spawn;                 // vị trí xuất phát của màn
    float huong = 1f;              // đang quay mặt: 1 = phải, -1 = trái
    float nextFire = 0f;           // thời điểm được bắn tiếp
    float animTimer = 0f;          // đếm giờ chuyển khung hình chạy

    Transform sung;                // khẩu súng
    SpriteRenderer sungSr;

    Sprite spIdle, spJump;
    Sprite[] spRun = new Sprite[3];
    static readonly int[] chuoiChay = { 0, 1, 0, 2 };

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        spawn = transform.position;
        GameManager.Instance.player = this;

        // Nạp ảnh nhân vật từ thư mục Resources/Sprites
        spIdle = Resources.Load<Sprite>("Sprites/nv_idle");
        spJump = Resources.Load<Sprite>("Sprites/nv_jump");
        for (int i = 0; i < 3; i++)
            spRun[i] = Resources.Load<Sprite>("Sprites/nv_run" + i);

        // Khẩu súng là một đối tượng con, xoay theo hướng ngắm
        var g = new GameObject("Sung");
        g.transform.SetParent(transform);
        sungSr = g.AddComponent<SpriteRenderer>();
        Sprite sp = Resources.Load<Sprite>("Sprites/sung");
        if (sp != null)
        {
            sungSr.sprite = sp;
        }
        else
        {
            sungSr.sprite = Bullet.HinhVuong();
            sungSr.color = Color.gray;
            g.transform.localScale = new Vector3(0.7f, 0.2f, 1f);
        }
        sungSr.sortingOrder = 6;
        sung = g.transform;
    }

    void Update()
    {
        // Chạy trái/phải bằng A D hoặc mũi tên
        float ngang = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(ngang * speed, rb.linearVelocity.y);
        if (ngang != 0) huong = Mathf.Sign(ngang);

        // Hướng bắn: ngang, chéo lên (W + chạy) hoặc thẳng lên (chỉ W)
        bool len = Input.GetAxisRaw("Vertical") > 0.5f;
        Vector2 dir = new Vector2(huong, 0f);
        if (len)
        {
            if (ngang != 0) dir = new Vector2(huong, 1f).normalized;
            else dir = Vector2.up;
        }

        // Đặt và xoay khẩu súng theo hướng bắn
        Vector3 vai = new Vector3(0f, 0.1f, 0f);
        sung.localPosition = vai + (Vector3)(dir * 0.55f);
        sung.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        sungSr.flipY = dir.x < 0f;

        // Nhảy bằng Space (chỉ khi đang đứng trên đất)
        if (Input.GetKeyDown(KeyCode.Space) && onGround)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // Bắn bằng phím J hoặc chuột trái (giữ để bắn liên tục)
        if ((Input.GetKey(KeyCode.J) || Input.GetMouseButton(0)) && Time.time >= nextFire)
        {
            nextFire = Time.time + 0.2f;
            Bullet.Ban(transform.position + vai + (Vector3)(dir * 1.0f), dir, true);
        }

        // Rơi xuống vực thì mất 1 mạng
        if (transform.position.y < -10f)
        {
            GameManager.Instance.Lose(true);
        }

        CapNhatHinh(ngang);
    }

    // Chọn khung hình: đứng, chạy, nhảy; quay mặt; nhấp nháy khi bất tử
    void CapNhatHinh(float ngang)
    {
        if (spIdle != null)
        {
            if (!onGround)
            {
                sr.sprite = spJump;
            }
            else if (Mathf.Abs(ngang) > 0.1f)
            {
                animTimer += Time.deltaTime;
                int i = ((int)(animTimer / 0.1f)) % chuoiChay.Length;
                sr.sprite = spRun[chuoiChay[i]];
            }
            else
            {
                animTimer = 0f;
                sr.sprite = spIdle;
            }
            sr.flipX = huong < 0f;
        }

        bool bat = GameManager.Instance.DangBatTu;
        float a = (bat && ((int)(Time.time * 12f)) % 2 == 0) ? 0.3f : 1f;
        Color mau = new Color(1f, 1f, 1f, a);
        sr.color = mau;
        sungSr.color = mau;
    }

    // Quay về vị trí xuất phát (khi mất mạng mà còn mạng)
    public void Respawn()
    {
        transform.position = spawn;
        rb.linearVelocity = Vector2.zero;
        onGround = false;
    }

    // Camera chạy theo nhân vật theo chiều ngang
    void LateUpdate()
    {
        if (cam != null)
            cam.position = new Vector3(transform.position.x, 0f, -10f);
    }

    void OnCollisionStay2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground")) onGround = true;
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground")) onGround = false;
    }

    // Chạm thẳng vào quái thì mất mạng
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            GameManager.Instance.Lose();
        }
    }
}
