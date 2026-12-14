using UnityEngine;
using UnityEngine.InputSystem;
public class Mortar_shell : MonoBehaviour
{
    [Header("‘_‚¤ƒ^[ƒQƒbƒg")]
    [SerializeField] public Transform boss;
    [Header("UŒ‚İ’è")]
    [SerializeField] private GameObject bulletPrefab; // ”­Ë‚·‚é’e‚ÌƒvƒŒƒnƒu
    [SerializeField] private Transform firePoint;     // ’e‚Ì”­ËŒû
    [SerializeField] private float bulletSpeed = 20f;   // ’e‚Ì‘¬“x
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            Debug.Log("”—Œ‚–CI");
            ShootAt(boss);
        }
    }

    public void ShootAt(Transform target)
    {

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        //transform.LookAt(target);
        //transform.rotation = (MortarRad);
        if (rb != null)
        {
            rb.AddForce(transform.up * bulletSpeed, ForceMode.Impulse);
        }
    }
}
