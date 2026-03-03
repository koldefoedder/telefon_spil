using UnityEngine;

public class FastBrick : BaseBrick
{

    void Awake()
    {
        gravityScale = 2f;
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
