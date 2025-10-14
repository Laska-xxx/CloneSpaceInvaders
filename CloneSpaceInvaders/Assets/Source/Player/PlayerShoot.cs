using System.Collections;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private float cooldown = 0.3f;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawnPos;

    private InputController _input;
    private bool _isCooldown = false;

    public void Initialize(InputController input)
    {
        this._input = input;
        _input.ShootEvent.AddListener(Shoot);
    }

    private void Shoot()
    {
        if (!_isCooldown)
        {
            var curBullet = Instantiate(bulletPrefab, bulletSpawnPos);
            curBullet.GetComponent<Bullet>().InitializeBullet(true);
            StartCoroutine(Cooldown());
        }
    }
    private IEnumerator Cooldown()
    {
        _isCooldown = true;
        yield return new WaitForSeconds(cooldown);
        _isCooldown = false;    
    }
}
