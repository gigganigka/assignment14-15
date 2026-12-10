using TMPro;
using UnityEngine;
public sealed class ReleasePoolLabel : MonoBehaviour
{
    TMP_Text label;
    void Awake() { label = GetComponentInChildren<TMP_Text>(true); }
    void Update() { if (label != null) label.text = ProjectilePool.EnabledForComparison ? "POOL: ON" : "POOL: OFF"; }
}
