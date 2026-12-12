using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    public Renderer rend;
    public Color FlashColor = Color.white;
    public float FlashDuration = 0.1f;

    private Color OriginalColor;

    private void Start()
    {
        OriginalColor = rend.material.color;
    }

    private IEnumerator DoFlash()
    {
        rend.material.color = FlashColor;
        yield return new WaitForSeconds(FlashDuration);
        rend.material.color = OriginalColor;
    }

    public void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(DoFlash());
    }
}
