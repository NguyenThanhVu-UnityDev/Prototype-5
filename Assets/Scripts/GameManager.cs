using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] List<GameObject> targets;
    [SerializeField] float spawnRate = 1.0f;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI gameoverText;
    [SerializeField] Button restartButton;
    [SerializeField] GameObject titleScreen;

    private int score = 0;
    private bool isGameActive;

    public bool IsGameActive { get => isGameActive; }

    private void Start()
    {
    }

    public void AddScore(int scoreToAdd)
    {
        score += scoreToAdd;
        if (scoreText != null) scoreText.text = "Score: " + score;
    }

    public void OnStartGame(int difficulty)
    {
        isGameActive = true;
        score = 0;
        if (difficulty != 0) spawnRate /= difficulty;

        StartCoroutine(SpawnTarget());
        AddScore(0);

        if (titleScreen != null) titleScreen.SetActive(false);
    }

    public void OnGameOver()
    {
        if (gameoverText != null) gameoverText.gameObject.SetActive(true);
        if (restartButton != null) restartButton.gameObject.SetActive(true);
        isGameActive = false;
    }

    public void OnRestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    IEnumerator SpawnTarget()
    {
        while (isGameActive)
        {
            yield return new WaitForSeconds(spawnRate);
            int spawnIndex = Random.Range(0, targets.Count);
            Instantiate(targets[spawnIndex]);
        }
    }
}
