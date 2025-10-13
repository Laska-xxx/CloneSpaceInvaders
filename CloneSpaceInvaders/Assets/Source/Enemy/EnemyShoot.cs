using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawnPos;

    public void Shoot()
    {
        var curBullet = Instantiate(bulletPrefab, bulletSpawnPos);
        curBullet.GetComponent<Bullet>().InitializeBullet(false);
    }
}
