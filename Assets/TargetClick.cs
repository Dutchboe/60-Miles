using System.Collections;
using UnityEngine;

public class TargetClick : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameManager gameManager;
    public float MinX = -7.1f, MaxX = 7.1f;
    public float MinY = -4.05f, MaxY = 2.2f;

    Vector3 originalScale;

    public AudioSource clickSound;
    public ParticleSystem clickEffect;

    void OnMouseDown()
    {
        if (gameManager.gameOver) return;

        gameManager.IncreaseScore();
        StartCoroutine(ClickEffect());
        clickSound.Play();
        clickEffect.transform.position = transform.position;
        clickEffect.Play();
        MoveTarget();
    }

    void MoveTarget()
    {
        float randomX = Random.Range(MinX, MaxX);
        float randomY = Random.Range(MinY, MaxY);
        transform.position = new Vector2(randomX, randomY);
    }

    IEnumerator ClickEffect()
    {
        transform.localScale = originalScale * 1.2f;
        yield return new WaitForSeconds(0.2f);
        transform.localScale = originalScale;
    }

    public void ResetPosition()
    {
            transform.position = new Vector2(0, 0);
    }
    void Start()
    {
        originalScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
