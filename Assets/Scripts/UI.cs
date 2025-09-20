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

    void Start()
    {
    }
    void Update()
    {
        // Actualiza la puntuacion mostrada con la distancia recorrida.
        score.text = ((int)road.traveledDistance).ToString() + " m";
        if (player.gameOver)
        {
            scoreScreen.SetActive(false);
            gameOverScreen.SetActive(true);

        }
    }

    public void Replay()
    {
        // Recarga la escena activa para reiniciar la partida.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Pause()
    {
        // Alterna la escala de tiempo para pausar o reanudar el juego.
        Time.timeScale = Time.timeScale == 1f ? 0f : 1;
    }
}
