using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using System.Collections.Generic;

public class Gestures_Swipe : MonoBehaviour
{
    [SerializeField] GameObject SlowBrickPrefab;
    [SerializeField] GameObject FastBrickPrefab;
    [SerializeField] GameObject playerSquare;
    [SerializeField] float swipeSpeed = 0.01f;

    // Store references to all bricks
    public List<GameObject> slowBricks = new List<GameObject>();
    public List<GameObject> fastBricks = new List<GameObject>();

    Vector2 lastPosition;
    bool isSwiping = false;

    void Awake()
    {
        EnhancedTouchSupport.Enable();
    }

    void Update()
    {
        if (touch.activeTouches.Count < 1)
        {
            isSwiping = false;
            return;
        }

        var touch1 = touch.activeTouches[0];

        if (!isSwiping)
        {
            lastPosition = touch1.screenPosition;
            isSwiping = true;
            return;
        }

        Vector2 delta = touch1.screenPosition - lastPosition;

        // Detect right swipe (adjust threshold as needed)
        if (delta.x > 50f)
        {
            MoveBricksToRight();
        }

        playerSquare.transform.position += new Vector3(delta.x, delta.y, 0) * swipeSpeed;

        lastPosition = touch1.screenPosition;
    }

    void MoveBricksToRight()
    {
        float rightEdge = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, 0, 0)).x;

        foreach (var brick in slowBricks)
        {
            if (brick != null)
            {
                Vector3 pos = brick.transform.position;
                pos.x = rightEdge;
                brick.transform.position = pos;
            }
        }
        foreach (var brick in fastBricks)
        {
            if (brick != null)
            {
                Vector3 pos = brick.transform.position;
                pos.x = rightEdge;
                brick.transform.position = pos;
            }
        }
    }
}