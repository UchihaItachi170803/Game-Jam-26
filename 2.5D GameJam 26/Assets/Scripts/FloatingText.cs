using UnityEngine;

public class FloatingText : MonoBehaviour
{
    public float DestroyTime = 3f;

    private void Start()
    {
        Destroy(gameObject, DestroyTime);
    }
}
