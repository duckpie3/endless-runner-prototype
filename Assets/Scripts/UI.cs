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
    void Update()
    {
        // Actualiza la puntuacion mostrada con la distancia recorrida.
        score.text = ((int)road.traveledDistance).ToString();
        if (player.gameOver)
        {
            scoreScreen.SetActive(false);
            gameOverScreen.SetActive(true);
            gameOverScreen.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "Score: " + score.text;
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
        int pause = Time.timeScale == 1 ? 0 : 1;
        Time.timeScale = pause;
        transform.GetChild(1).GetComponent<Image>().enabled = pause != 1;
        transform.GetChild(1).transform.GetChild(1).gameObject.SetActive(pause != 1);
    }
}
