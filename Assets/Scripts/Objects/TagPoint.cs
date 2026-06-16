using UnityEngine;

public class TagPoint : MonoBehaviour
{
    [Header("Tag associé")]
    public string tagToReveal;

    [Header("Visuel")]
    public Light glowLight;
    public float glowIntensity = 1.5f;

    private bool isRevealed = false;

    public bool IsRevealed => isRevealed;

void Awake()
{
    if (glowLight != null)
        glowLight.gameObject.SetActive(false);
}

public void ActivateGlow()
{
    if (glowLight != null)
    {
        glowLight.gameObject.SetActive(true);
        glowLight.intensity = glowIntensity;
    }
}
    public void Reveal()
    {
        if (isRevealed) return;
        isRevealed = true;

        // Éteint la lueur
        if (glowLight != null)
            glowLight.intensity = 0f;

        gameObject.SetActive(false);
    }

    // Gizmo visible uniquement en éditeur
    void OnDrawGizmos()
    {
        Gizmos.color = isRevealed ?
            new Color(0.3f, 0.3f, 0.3f, 0.3f) :
            new Color(1f, 0.8f, 0f, 0.8f);
        Gizmos.DrawSphere(transform.position, 0.05f);
        Gizmos.DrawLine(transform.position,
            transform.position + transform.up * 0.1f);
    }
}