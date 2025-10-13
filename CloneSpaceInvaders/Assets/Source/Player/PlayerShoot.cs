using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private InputController input;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawnPos;

    private void Awake()
    {
        input.ShootEvent.AddListener(Shoot);
    }

    private void Shoot()
    {
        var curBullet = Instantiate(bulletPrefab, bulletSpawnPos);
        curBullet.GetComponent<Bullet>().InitializeBullet(true);
    }
}
