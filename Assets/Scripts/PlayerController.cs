using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Dasar dari tutorial Unity Learn "Roll-a-Ball" (gerak, hitung pick up, menang).
// MODIFIKASI 1: lompat dengan ground check (OnJump + IsGrounded).
// Bagian timer / kalah / restart ada di GameManager (MODIFIKASI 2).
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public TextMeshProUGUI countText;

    [Header("MODIFIKASI 1 - Lompat")]
    public float jumpForce = 5f;
    public float groundCheckExtra = 0.1f;

    private Rigidbody rb;
    private int count;
    private float movementX;
    private float movementY;
    private bool jumpRequested;
    private float radius;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        radius = GetComponent<SphereCollider>().radius * transform.localScale.y;
        SetCountText();
    }

    // Dipanggil oleh PlayerInput (Behavior: Send Messages) untuk action "Move".
    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    // MODIFIKASI 1: dipanggil untuk action "Jump" (Space / tombol A gamepad).
    void OnJump(InputValue value)
    {
        if (value.isPressed) RequestJump();
    }

    public void RequestJump()
    {
        jumpRequested = true;
    }

    // MODIFIKASI 1: bola dianggap di tanah jika raycast ke bawah mengenai collider
    // dalam jarak (jari-jari + sedikit toleransi). Mencegah lompat berkali-kali di udara.
    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, radius + groundCheckExtra,
                               ~0, QueryTriggerInteraction.Ignore);
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);

        if (jumpRequested)
        {
            if (IsGrounded()) rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpRequested = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
            if (GameManager.Instance != null) GameManager.Instance.OnPickUpCollected(count);
        }
    }

    void SetCountText()
    {
        if (countText != null) countText.text = "Count: " + count.ToString();
    }

    // Dipakai GameManager untuk membekukan bola saat permainan selesai.
    public void Freeze()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
    }
}
