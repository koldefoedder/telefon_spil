using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    Rigidbody2D rb;
    public DodgerAttributes attributes;

    [SerializeField] InputSystem inputSystem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        attributes = new DodgerAttributes(100, 100, 0);
    }

    // Update is called once per frame
    void Update()
    {
        float moveDir = 0;

        Vector2 screenPos;

        if (inputSystem.IsPressing(out screenPos))
        {

            if (inputSystem.IsPressing(out screenPos))
            {
                Vector3 touchPos = Camera.main.ScreenToWorldPoint
                (new Vector3(screenPos.x, screenPos.y, 0f));

                if (touchPos.x < 0)
                {
                    moveDir = -1;
                }
                else
                {
                    moveDir = 1;
                }
            }
             Vector3 viewportPos = Camera.main.ScreenToViewportPoint(rb.position);

            if ((viewportPos.x <= 0f && moveDir < 0) || (viewportPos.x >= 1f && moveDir > 0))
            {
                moveDir = 0;
            }

            rb.linearVelocityX = moveDir * moveSpeed;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            attributes.dodgerHealth -= 20;
            Debug.Log ("Dodger Health: " + attributes.dodgerHealth);
            collision.gameObject.SetActive(false);
            Handheld.Vibrate(); 

            if (attributes.dodgerHealth <= 0)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

}
