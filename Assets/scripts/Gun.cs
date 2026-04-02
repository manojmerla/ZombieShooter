using UnityEngine;

public class Gun : MonoBehaviour
{
    public GameObject bulletPrefab;
    public GameObject muzzlefire;
    public Transform firePoint;

    public float bulletSpeed = 60f;
    public float fireRate = 0.3f;

    [Header("Ammo")]
    public int maxBullets = 20;
    public float reloadTime = 1.5f;

    int currentBullets;
    bool isReloading;

    [Header("Audio")]
    public AudioSource fireSound;
    public AudioSource reloadSound;
    public AudioSource emptySound;

    float nextFireTime;

    void Start()
    {
        currentBullets = maxBullets;
        muzzlefire.SetActive(false);
    }

    void Update()
    {
        if (isReloading) return;

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (currentBullets < maxBullets)
                StartCoroutine(Reload());
            return;
        }

        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            if (currentBullets > 0)
            {
                Shoot();
                nextFireTime = Time.time + fireRate;
            }
            else
            {
                emptySound.Play();
                muzzlefire.SetActive(false);
                nextFireTime = Time.time + fireRate;
            }
        }
    }

    void Shoot()
    {
        currentBullets--;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.velocity = firePoint.forward * bulletSpeed;

        muzzlefire.SetActive(true);
        Invoke(nameof(DisableMuzzle), 0.05f);

        fireSound.Play();
        Debug.Log("Bullet Fired. Left: " + currentBullets);
    }

    System.Collections.IEnumerator Reload()
    {
        isReloading = true;
        muzzlefire.SetActive(false);
        reloadSound.Play();

        yield return new WaitForSeconds(reloadTime);

        currentBullets = maxBullets;
        isReloading = false;
        Debug.Log("Reloaded");
    }

    void DisableMuzzle()
    {
        muzzlefire.SetActive(false);
    }
}
