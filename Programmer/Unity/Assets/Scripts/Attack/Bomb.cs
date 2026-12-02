using UnityEngine;

public class Bomb : MonoBehaviour
{
    [Header("爆発時に出てくるオブジェクト")]
    [SerializeField] GameObject bomb;

    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (rb.linearVelocity.sqrMagnitude > 0.1f)
        {
            transform.rotation = Quaternion.FromToRotation(Vector3.up, rb.linearVelocity.normalized);
        }
        if (rb.linearVelocity.y < 0)
        {
            rb.AddForce(Vector3.down * 10, ForceMode.Acceleration);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        Instantiate(bomb, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
