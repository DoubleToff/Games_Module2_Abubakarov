using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIFX : MonoBehaviour
{
    public static UIFX instance;
    public Image flashImage;

    void Awake()
    {
        instance = this;
    }

    public void Flash(Color color, float duration = 0.4f)
    {
        if (flashImage == null) return;
        StopAllCoroutines();
        StartCoroutine(FlashRoutine(color, duration));
    }

    private IEnumerator FlashRoutine(Color col, float duration)
    {
        float half = duration / 2f;
        for (float t = 0; t < half; t += Time.deltaTime)
        {
            float a = Mathf.Lerp(0f, col.a, t / half);
            flashImage.color = new Color(col.r, col.g, col.b, a);
            yield return null;
        }
        for (float t = 0; t < half; t += Time.deltaTime)
        {
            float a = Mathf.Lerp(col.a, 0f, t / half);
            flashImage.color = new Color(col.r, col.g, col.b, a);
            yield return null;
        }
        flashImage.color = new Color(col.r, col.g, col.b, 0f);
    }
}
