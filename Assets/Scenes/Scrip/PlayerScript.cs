using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float speed = 4f;
    private Rigidbody rb;

    void Awake() => rb = GetComponent<Rigidbody>();

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 dir = new Vector3(h, 0f, v);
        rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);
    }
}