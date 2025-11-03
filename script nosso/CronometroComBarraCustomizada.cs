using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CronometroComBarraCustomizada : MonoBehaviour
{
    public float tempoTotal = 60; // Tempo total em segundos
    public float tempoRestante;
    public Image barraProgresso;
    public Text textoTempo;
    public string nomeCenaGameOver = "CenaGameOver";

    void Start()
    {
        tempoRestante = tempoTotal;
        barraProgresso.fillAmount = 1;
    }

    void Update()
    {
        tempoRestante -= Time.deltaTime;
        barraProgresso.fillAmount = tempoRestante / tempoTotal;

        ExibirTempo(tempoRestante);

        if (tempoRestante >= 100)
        {
            SceneManager.LoadScene(nomeCenaGameOver);
        }
    }

    void ExibirTempo(float tempo)
    {
        int minutos = Mathf.FloorToInt(tempo / 60);
        int segundos = Mathf.FloorToInt(tempo % 60);
        textoTempo.text = string.Format("{0:00}:{1:00}", minutos, segundos);
    }
}