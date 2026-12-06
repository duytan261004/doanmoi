using UnityEngine;
using UnityEngine.SceneManagement;

// Gắn script này vào một Empty GameObject tên "GameManager" (mỗi màn có 1 cái)
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public PlayerController player;
    public int bossHp = 0;       // máu boss hiện tại (để vẽ thanh máu)
    public int bossMax = 0;

    // static: giữ nguyên giá trị khi chuyển màn
    static int score = 0;
    static int savedScore = 0;   // điểm lúc bắt đầu màn
    static int lives = 3;        // số mạng

    int state = 0;               // 0 = đang chơi, 1 = hết mạng, 2 = thắng cả game, 3 = vừa hạ boss
    float batTuDen = 0f;         // bất tử ngắn sau khi mất mạng

    // Người chơi đang trong thời gian bất tử (để nhấp nháy)
    public bool DangBatTu
    {
        get { return Time.time < batTuDen; }
    }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        score = savedScore;
    }

    public void AddScore(int n) { score += n; }

    public void Lose(bool boQuaBatTu = false)
    {
        if (state != 0) return;
        if (!boQuaBatTu && Time.time < batTuDen) return;

        lives--;
        if (lives <= 0)
        {
            state = 1;
            Time.timeScale = 0f;
        }
        else
        {
            batTuDen = Time.time + 2f;
            if (player != null)
            {
                Hieuung.No(player.transform.position, 1.2f);
                player.Respawn();
            }
        }
    }

    // Gọi khi hạ được boss
    public void Win()
    {
        if (state != 0) return;
        state = 3;
        Invoke("SauKhiThang", 1.5f);
    }

    void SauKhiThang()
    {
        int manTiep = SceneManager.GetActiveScene().buildIndex + 1;
        if (manTiep < SceneManager.sceneCountInBuildSettings)
        {
            savedScore = score;
            SceneManager.LoadScene(manTiep);
        }
        else
        {
            state = 2;
            Time.timeScale = 0f;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (state == 0)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            else if (state == 1 || state == 2)
            {
                savedScore = 0;
                lives = 3;
                SceneManager.LoadScene(0);
            }
        }
    }

    // Vẽ chữ và thanh máu lên màn hình (không cần tạo Canvas)
    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 28;
        style.normal.textColor = Color.white;

        int man = SceneManager.GetActiveScene().buildIndex + 1;
        int tong = SceneManager.sceneCountInBuildSettings;
        GUI.Label(new Rect(20, 20, 800, 50),
                  "Màn: " + man + "/" + tong + "    Điểm: " + score + "    Mạng: " + lives, style);

        GUIStyle nho = new GUIStyle(GUI.skin.label);
        nho.fontSize = 18;
        nho.normal.textColor = Color.white;
        GUI.Label(new Rect(20, Screen.height - 40, 1000, 30),
                  "A/D: chạy   W: ngắm lên   Space: nhảy   J hoặc chuột trái: bắn   R: chơi lại", nho);

        // Thanh máu boss
        if (bossMax > 0 && bossHp > 0)
        {
            GUI.color = Color.red;
            GUI.DrawTexture(new Rect(Screen.width - 340, 30, 300f * bossHp / bossMax, 20), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(Screen.width - 340, 50, 300, 30), "BOSS", nho);
        }

        if (state == 1)
            GUI.Label(new Rect(Screen.width / 2 - 250, Screen.height / 2 - 30, 800, 60),
                      "HẾT MẠNG! Nhấn R để chơi lại từ màn 1", style);
        else if (state == 2)
            GUI.Label(new Rect(Screen.width / 2 - 250, Screen.height / 2 - 30, 800, 60),
                      "CHIẾN THẮNG! Tổng điểm: " + score + ". Nhấn R để chơi lại", style);
        else if (state == 3)
            GUI.Label(new Rect(Screen.width / 2 - 200, Screen.height / 2 - 30, 800, 60),
                      "HẠ BOSS! Đang qua màn...", style);
    }
}
