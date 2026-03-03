using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] BaseBrick[] brickPrefabs;
    public Player player;

    [SerializeField] float spawnRate;

    bool gameStarted = false;

    int score = 0;

    Vector2 screenPos;

    [SerializeField] TextMeshProUGUI scoreText;

    [SerializeField] TextMeshProUGUI tapText;



    // Update is called once per frame
    void spawnEnemy()
    {
        float randomX = Random.Range(0f, 1f);

        int randomBrickIndex = Random.Range(0, 2);

        Vector2 viewPortPos = new Vector2(randomX, 1f);

        Vector2 worldPos = Camera.main.ViewportToWorldPoint(viewPortPos);

        Instantiate(brickPrefabs[randomBrickIndex], worldPos, Quaternion.identity);

        score++;

        player.attributes.setScore(score);

        UpdateText(player.attributes.dodgerScore);
    }

    void StartSpawning()
    {
        InvokeRepeating("spawnEnemy", 0.5f, spawnRate); 
    }

    private void Update()
    {
        if (transform.GetComponent<InputSystem>().IsPressing(out screenPos) && !gameStarted)
        {
            StartSpawning();
            gameStarted = true;
            tapText.gameObject.SetActive(false);
        }

        Debug.Log("Current Score: " + score);
    }

    void UpdateText(int score)
    {
        scoreText.text = score.ToString();;
    }
}
