using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    [Header("SFX / VFX")]
    public AudioClip coinSfx;
    public GameObject coinParticlePrefab;
    public Color uiFlashColor = new Color(1f, 0.9f, 0.3f, 0.6f);

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (AudioManager.instance != null) AudioManager.instance.PlaySFX(coinSfx, 1f);

        if (coinParticlePrefab != null)
        {
            GameObject p = Instantiate(coinParticlePrefab, transform.position, Quaternion.identity);
            ParticleSystem ps = p.GetComponent<ParticleSystem>();
            if (ps != null) ps.Play();
            Destroy(p, 2f);
        }

        if (UIFX.instance != null) UIFX.instance.Flash(uiFlashColor, 0.4f);

        if (GameManager.instance != null) GameManager.instance.AddScore(1);

        Destroy(gameObject);
    }
}
