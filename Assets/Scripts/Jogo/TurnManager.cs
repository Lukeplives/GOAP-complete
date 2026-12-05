
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public static bool TurnoAliensIniciado { get; private set; }

    [SerializeField] private GameObject startTurnButton;
    public event Action<int> OnPontosAlterados;
    [SerializeField] private float duracaoTurno = 60f;
    [SerializeField] private TMP_Text timerText;

    [Header("Spawn dos Aliens")]
    [SerializeField] private Alien[] alienPrefabs;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Embarque")]
    [SerializeField] private Transform pontoEmbarque;
    public static bool TurnoAliensEncerrando { get; private set; }

    private List<Alien> aliensAtivos = new();
    private List<Alien> aliensDesativados = new();

    private float tempoRestante;

    public int Pontos { get; private set; }
    public static TurnManager Instancia { get; private set; }

    private void Awake()
    {
            Instancia = this;
        TurnoAliensIniciado = false;
        TurnoAliensEncerrando = false;
        Pontos = 0;
    }
    private void Update()
    {
        if (!TurnoAliensIniciado)
            return;

        tempoRestante -= Time.deltaTime;

        tempoRestante = Mathf.Max(tempoRestante, 0);

        AtualizarTimer();

        if (tempoRestante <= 0)
        {
            FinalizarTempoTurno();
        }
    }
    private void AtualizarTimer()
    {
        int minutos = Mathf.FloorToInt(tempoRestante / 60);
        int segundos = Mathf.FloorToInt(tempoRestante % 60);

        timerText.text = $"{minutos:00}:{segundos:00}";
    }
    private void FinalizarTempoTurno()
    {
        TurnoAliensIniciado = false;

        Debug.Log("Tempo encerrado! Aliens indo para o embarque.");

        IniciarEmbarque();
    }

    public void IniciarTurnoAliens()
    {
        if (TurnoAliensIniciado)
            return;

        startTurnButton.SetActive(false);

        InstanciarAliens();

        tempoRestante = duracaoTurno;
        AtualizarTimer();

        TurnoAliensIniciado = true;

        Debug.Log("Novo turno dos aliens iniciado!");
    }

    public void AdicionarPontos(int quantidade)
    {
        Pontos += quantidade;

        OnPontosAlterados?.Invoke(Pontos);

        Debug.Log($"Pontuação atual: {Pontos}");
    }

    private void InstanciarAliens()
    {
        // Remove os aliens da rodada anterior.
        foreach (Alien alien in aliensDesativados)
        {
            if (alien != null)
                Destroy(alien.gameObject);
        }

        aliensDesativados.Clear();
        aliensAtivos.Clear();

        for (int i = 0; i < alienPrefabs.Length; i++)
        {
            if (alienPrefabs[i] == null || spawnPoints.Length == 0)
                continue;

            Transform spawn = spawnPoints[i % spawnPoints.Length];

            Alien novoAlien = Instantiate(
                alienPrefabs[i],
                spawn.position,
                spawn.rotation
            );

            aliensAtivos.Add(novoAlien);
        }
    }

    private void IniciarEmbarque()
    {
        foreach (Alien alien in aliensAtivos)
        {
            if (alien != null)
            {
                alien.IniciarEmbarque(pontoEmbarque);
            }
        }

        StartCoroutine(AguardarEmbarque());
    }

    private IEnumerator AguardarEmbarque()
    {
        while (true)
        {
            bool todosChegaram = true;

            foreach (Alien alien in aliensAtivos)
            {
                if (alien != null && !alien.EmbarqueConcluido)
                {
                    todosChegaram = false;
                    break;
                }
            }

            if (todosChegaram)
                break;

            yield return null;
        }

        // Todos chegaram ao embarque.
        foreach (Alien alien in aliensAtivos)
        {
            if (alien != null)
            {
                alien.gameObject.SetActive(false);
                aliensDesativados.Add(alien);
            }
        }

        aliensAtivos.Clear();

        // Libera o próximo turno do jogador.
        startTurnButton.SetActive(true);

        Debug.Log("Turno dos aliens finalizado!");
    }

    public void EncerrarTurnoAliens()
    {
        if (TurnoAliensEncerrando)
            return;

        TurnoAliensEncerrando = true;

        Debug.Log("Encerrando turno dos aliens!");

        Alien[] aliens = FindObjectsByType<Alien>(
            FindObjectsSortMode.None
        );

        foreach (Alien alien in aliens)
        {
            if (alien.gameObject.activeInHierarchy)
            {
                alien.IrParaEmbarque(pontoEmbarque);
            }
        }
    }
    public void EnviarAlienParaEmbarque(Alien alien)
    {
        if (alien == null || alien.EstaIndoParaEmbarque)
            return;

        alien.IrParaEmbarque(pontoEmbarque);
    }
}
