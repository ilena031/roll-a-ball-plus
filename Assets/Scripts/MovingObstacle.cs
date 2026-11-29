using UnityEngine;

// MODIFIKASI 3: balok yang bergerak bolak-balik antara posisi awal dan posisi awal + offset.
// Mathf.PingPong menghasilkan nilai 0..1..0 berulang; Rigidbody kinematic + MovePosition
// membuat balok bisa mendorong bola.
[RequireComponent(typeof(Rigidbody))]
public class MovingObstacle : MonoBehaviour
{
    public Vector3 offset = new Vector3(8f, 0f, 0f);
    public float speed = 3f;

    private Rigidbody rb;
    private Vector3 start;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        start = transform.position;
    }

    void FixedUpdate()
    {
        float t = Mathf.PingPong(Time.time * speed / offset.magnitude, 1f);
        rb.MovePosition(start + offset * t);
    }
}
