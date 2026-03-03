using UnityEngine;

public abstract class BaseBrick : MonoBehaviour
{
    protected float gravityScale = 1f;

    void Start()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale;
    }

}
