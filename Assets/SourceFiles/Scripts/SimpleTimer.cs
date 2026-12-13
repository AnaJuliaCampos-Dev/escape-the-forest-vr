using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SimpleTimer : MonoBehaviour
{
    [Header("HUD e Tempo")]
    public TMP_Text timerText; // Arraste o Timer_TMP aqui
    public float tempoRestante = 60f;
    public float tempoParaReiniciarVitoria = 3f;

    [Header("Áudios")]
    public AudioSource trilhaSonora;   // Arraste a Main Camera aqui
    public AudioClip ruidoTempoZerado; // Arraste o som de aviso (ex: estática/bipe) aqui
    public AudioClip somJumpscare;     // Arraste o grito/som do jumpscare aqui
    public float atrasoAntesDoSusto = 1.0f; // Tempo do ruído antes de abrir a imagem

    [Header("Jumpscare Final")]
    public GameObject painelJumpscare; // Arraste o Painel_Jumpscare aqui
    public float duracaoJumpscare = 4.0f; // Tempo que a imagem fica na tela antes de reiniciar

    private bool acabou = false;

    private void Update()
    {
        if (acabou) return;

        int fusiveisRestantes = FindObjectsByType<Pickup>(FindObjectsSortMode.None).Length;

        if (fusiveisRestantes == 0)
        {
            acabou = true;
            if (timerText != null)
            {
                timerText.color = Color.green;
                timerText.text = "COMPLETO! | Fusíveis: 0";
            }
            StartCoroutine(ReiniciarAposVitoria());
            return;
        }

        tempoRestante -= Time.deltaTime;

        if (tempoRestante <= 0f)
        {
            tempoRestante = 0f;
            acabou = true;
            StartCoroutine(SequenciaJumpscare());
        }

        if (timerText != null)
        {
            int minutos = Mathf.FloorToInt(tempoRestante / 60f);
            int segundos = Mathf.FloorToInt(tempoRestante % 60f);
            timerText.text = $"Tempo: {minutos:00}:{segundos:00} | Fusíveis: {fusiveisRestantes}";
        }
    }

    private IEnumerator SequenciaJumpscare()
    {
        if (timerText != null)
        {
            timerText.color = Color.red;
        }

        if (trilhaSonora != null)
        {
            trilhaSonora.Stop();

            if (ruidoTempoZerado != null)
            {
                trilhaSonora.PlayOneShot(ruidoTempoZerado, 1f);
            }
        }

        yield return new WaitForSeconds(atrasoAntesDoSusto);

        // Para o ruído de aviso, prepara o clipe do susto e dispara junto com a imagem
        if (trilhaSonora != null && somJumpscare != null)
        {
            trilhaSonora.Stop();
            trilhaSonora.clip = somJumpscare;
            trilhaSonora.loop = false;
            trilhaSonora.Play();
        }

        if (painelJumpscare != null)
        {
            painelJumpscare.SetActive(true);
        }

        yield return new WaitForSeconds(duracaoJumpscare);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private IEnumerator ReiniciarAposVitoria()
    {
        yield return new WaitForSeconds(tempoParaReiniciarVitoria);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}