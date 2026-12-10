using UnityEngine;
using UnityEngine.Pool;

// One scene-owned pool per projectile prefab. Use the same counters in the Profiler demo.
public sealed class ProjectilePool : MonoBehaviour
{
    ObjectPool<Projectile> pool;
    Projectile prefab;
    public static bool EnabledForComparison { get; set; } = true;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetComparison() { EnabledForComparison = true; }
    public int Active => pool == null ? 0 : pool.CountActive;
    public int Total => pool == null ? 0 : pool.CountAll;
    public void Initialize(Projectile source, int warm = 24)
    {
        prefab = source;
        pool = new ObjectPool<Projectile>(Create, null, p => p.gameObject.SetActive(false),
            p => Destroy(p.gameObject), true, warm, 128);
        var prepared = new Projectile[warm];
        for (int i = 0; i < warm; i++) prepared[i] = pool.Get();
        foreach (Projectile p in prepared) pool.Release(p);
    }
    Projectile Create()
    {
        Projectile p = Instantiate(prefab, transform);
        p.gameObject.SetActive(false);
        p.AttachPool(this);
        return p;
    }
    public Projectile Spawn(Vector3 position, Vector2 direction)
    {
        Projectile p = pool.Get();
        p.transform.SetPositionAndRotation(position, Quaternion.identity);
        p.gameObject.SetActive(true);
        p.Launch(direction);
        return p;
    }
    public void Release(Projectile p) { if (pool != null) pool.Release(p); }
    void OnDestroy() { pool?.Clear(); pool = null; }
}
