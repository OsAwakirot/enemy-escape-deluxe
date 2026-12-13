using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 6f;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(x, 0, z);
        rb.MovePosition(transform.position + move * speed * Time.fixedDeltaTime);
    }
}