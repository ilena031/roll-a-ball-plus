using UnityEngine;

// Sesuai tutorial: memutar pick up agar menarik perhatian.
public class Rotator : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(new Vector3(15, 30, 45) * Time.deltaTime);
    }
}
