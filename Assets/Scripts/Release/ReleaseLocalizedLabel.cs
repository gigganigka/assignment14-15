using TMPro;
using UnityEngine;

[DefaultExecutionOrder(20000)]
public sealed class ReleaseLocalizedLabel : MonoBehaviour
{
    TMP_Text label;
    string source, rendered;
    int revision = -1;
    void Awake() { label = GetComponent<TMP_Text>(); }
    void LateUpdate()
    {
        if (label == null) return;
        bool changed = label.text != rendered;
        if (changed) source = label.text;
        if (!changed && revision == ReleaseLanguage.Revision) return;
        rendered = ReleaseLanguage.Translate(source);
        label.text = rendered; revision = ReleaseLanguage.Revision;
    }
}
