using UnityEngine;

public class CubeController : MonoBehaviour
{
    public float jumpForce = 7f;
    public float rollTorque = 200f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        // Apply torque without checking isGrounded
        if (Input.GetKey(KeyCode.RightArrow))
        {
            rb.AddTorque(Vector3.left * rollTorque); // ← Rotate like a wheel
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            rb.AddTorque(Vector3.right * rollTorque);
        }
    }
}
