using UnityEngine;

// БАЗОВЫЙ класс для снарядов: летит по прямой и исчезает через lifeTime секунд.
// Что делать при попадании - решает наследник (PlayerBullet, Fireball).
// Префаб снаряда: SpriteRenderer + Collider2D (Is Trigger) + Rigidbody2D (Kinematic) + скрипт.
public abstract class Projectile : MonoBehaviour
{
    public float speed;
    public float lifeTime;
    protected Vector2 direction = Vector2.right;
    ProjectilePool pool;
    float remaining;
    bool released;
    public void AttachPool(ProjectilePool owner) { pool = owner; }
    protected virtual void OnEnable() { remaining = lifeTime; released = false; }

    protected virtual void Awake()
    {
        if(this is PlayerBullet)
        {
            PlayerStats p=GameCatalog.Current.player; speed=p.bulletSpeed; lifeTime=p.bulletLifetime;
            ((PlayerBullet)this).damage=p.bulletDamage;
        }
        else
        {
            BossStats b=GameCatalog.Current.boss; speed=b.bulletSpeed; lifeTime=b.bulletLifetime;
            if(this is Fireball) ((Fireball)this).damage=b.bulletDamage;
        }
    }
    public void Launch(Vector2 dir)
    {
        direction = dir.normalized;
    }

    protected virtual void Start()
    {
        // Lifetime is reset in OnEnable for every reuse, including the first shot.
    }

    protected virtual void Update()
    {
        remaining -= Time.deltaTime;
        if (remaining <= 0f) { Despawn(); return; }
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }
    protected void Despawn()
    {
        if (released) return;
        released = true;
        if (pool != null) pool.Release(this); else Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;  // игнорируем монетки, зоны и т.п.
        OnHit(other);
    }

    protected abstract void OnHit(Collider2D other);
}
