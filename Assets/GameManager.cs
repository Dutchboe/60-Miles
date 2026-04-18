using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int score = 0;  
    public Text scoreText;

    public float timeLeft = 30f;
    public bool gameOver= false;

    public GameObject gameOverText;
    public GameObject restartButton;

    public Text timer;
    public GameObject target;

    public GameObject startPanel;
    public bool gameStarted = false;
    public GameObject quitBtn;

    public GameObject scoretextobject;
    public GameObject timertextobject;

    public AudioSource bgMusic;

    public void IncreaseScore() 
    {

        if (gameOver) return;

        score = score + 1;
        scoreText.text = "Score: " + score + "/60";
        Debug.Log("Score: " + score);
    }

    public void RestartGame()
    {
        score = 0;
        timeLeft = 30f;
        gameOver = false;
        target.GetComponent<TargetClick>().ResetPosition();

        scoreText.text = "Score: " + score + "/60";

        gameOverText.SetActive(false);
        restartButton.SetActive(false);
        quitBtn.SetActive(false);
    }

    public void startGame()
    {
        startPanel.SetActive(false);
        scoretextobject.SetActive(true);
        timertextobject.SetActive(true);
        target.SetActive(true);
        bgMusic.Play();
        gameStarted = true;
    }

    public void endGame()
    {
        Application.Quit();
    }

    void Start()
    {
        startPanel.SetActive(true);
        scoretextobject.SetActive(false);
        timertextobject.SetActive(false);
        gameOverText.SetActive(false);
        restartButton.SetActive(false);
        quitBtn.SetActive(false);
        target.SetActive(false );
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameStarted) return;
        if (gameOver) return;

        timeLeft = Mathf.Max(0, timeLeft - Time.deltaTime);
        timer.text = "Time: " + Mathf.FloorToInt(timeLeft);

        if(timeLeft <= 0)
        {
            timeLeft = 0;
            gameOver = true;

            gameOverText.SetActive(true);
            restartButton.SetActive(true);
            quitBtn.SetActive(true);

            Debug.Log("Game Over");
        }
    }
}
