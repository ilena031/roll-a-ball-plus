using UnityEngine;

// MODIFIKASI 3: palang berputar. Memakai Rigidbody kinematic + MoveRotation
// supaya physics ikut menghitung tabrakannya dan bola terdorong dengan benar.
[RequireComponent(typeof(Rigidbody))]
public class Spinner : MonoBehaviour
{
    public float degreesPerSecond = 90f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    void FixedUpdate()
    {
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, degreesPerSecond * Time.fixedDeltaTime, 0f));
    }
}
