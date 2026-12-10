using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public AudioClip shootSound;
    float nextFireTime;
    SpriteRenderer sr;
    Health health;
    ProjectilePool pool;

    void Awake() { sr = GetComponent<SpriteRenderer>(); health = GetComponent<Health>(); }
    void Start()
    {
        if (bulletPrefab == null) return;
        Projectile source = bulletPrefab.GetComponent<Projectile>();
        if (source == null) return;
        pool = new GameObject("Player bullet pool").AddComponent<ProjectilePool>();
        pool.Initialize(source);
    }
    void Update()
    {
        Keyboard keyboard=Keyboard.current;
        Gamepad pad=Gamepad.current;
        if((keyboard!=null && keyboard.xKey.wasPressedThisFrame) ||
           (pad!=null && pad.buttonWest.wasPressedThisFrame)) TryFire();
    }
    // Kept for existing PlayerInput SendMessage wiring. Update owns physical input.
    public void OnFire(InputValue value) { }
    public void TryFire()
    {
        if (ReleaseAds.Instance != null && ReleaseAds.Instance.Fullscreen) return;
        if (!isActiveAndEnabled || Time.timeScale <= 0f || Time.time < nextFireTime ||
            (health != null && health.CurrentHp <= 0) || bulletPrefab == null || firePoint == null) return;
        nextFireTime = Time.time + GameSettings.fireCooldown;
        bool left = sr != null && sr.flipX;
        Vector3 offset = firePoint.position - transform.position;
        if (left) offset.x = -offset.x;
        Vector2 direction = left ? Vector2.left : Vector2.right;
        GameObject bullet = pool != null && ProjectilePool.EnabledForComparison
            ? pool.Spawn(transform.position + offset, direction).gameObject
            : Instantiate(bulletPrefab, transform.position + offset, Quaternion.identity);
        SpriteRenderer bulletVisual=bullet.GetComponent<SpriteRenderer>();
        if(bulletVisual!=null && sr!=null) bulletVisual.sharedMaterial=sr.sharedMaterial;
        Projectile projectile = bullet.GetComponent<Projectile>();
        if (projectile != null) projectile.Launch(left ? Vector2.left : Vector2.right);
        Sfx.Play(SoundEvent.PlayerShot);
    }
}
