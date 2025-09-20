using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    public Road road;
    public TextMeshProUGUI score;
    [SerializeField] GameObject scoreScreen;
    [SerializeField] GameObject gameOverScreen;
    [SerializeField] Player player;
    // Update is called once per frame

    void Start()
    {
    }
    void Update()
    {
        score.text = ((int)road.traveledDistance).ToString() + " m";
        if (player.gameOver)
        {
            scoreScreen.SetActive(false);
            gameOverScreen.SetActive(true);

        }
    }

    public void Replay()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Pause()
    {
        Time.timeScale = Time.timeScale == 1f ? 0f : 1;
    }
}
