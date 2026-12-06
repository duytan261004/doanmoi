using UnityEngine;

// Lớp phong cảnh di chuyển chậm hơn camera để tạo cảm giác chiều sâu
[DefaultExecutionOrder(100)]
public class ParallaxLayer : MonoBehaviour
{
    public Transform cam;       // camera
    public float heSo = 0.5f;   // 1 = dính camera, nhỏ hơn = trôi chậm hơn (ở xa)

    float y;

    void Start()
    {
        y = transform.position.y;
    }

    void LateUpdate()
    {
        if (cam != null)
            transform.position = new Vector3(cam.position.x * heSo, y, 0f);
    }
}
