using UnityEngine;

public class PaddleController : MonoBehaviour
{
    public float speed = 12f;
    public float clampX = 7.5f;

    private void Update()
    {
        float input = Input.GetAxisRaw("Horizontal"); // A/D, Left/Right
        Vector3 pos = transform.position;
        pos.x += input * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -clampX, clampX);
        transform.position = pos;
    }

    // Power-up support:
    public void SetWidth(float newWidth)
    {
        Vector3 s = transform.localScale;
        s.x = newWidth;
        transform.localScale = s;
    }

    public float GetWidth()
    {
        return transform.localScale.x;
    }
}
