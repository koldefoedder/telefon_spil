using UnityEngine;

public class SlowBrick : BaseBrick
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        gravityScale = 0.5f;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);

        if (viewportPos.y < 0f)
        {
            Destroy(gameObject);
        }
    }
}
