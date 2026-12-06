
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public static bool TurnoAliensIniciado { get; private set; }
    public static bool TurnoAliensEncerrando { get; private set; }

    public static TurnManager Instancia { get; private set; }

    public event Action<int> OnPontosAlterados;
    public event Action<int> OnDinheiroAlterado;

    [SerializeField] private GameObject startTurnButton;
    [SerializeField] private float duracaoTurno = 60f;
    [SerializeField] private TMP_Text timerText;

    [Header("Spawn dos Aliens")]
    [SerializeField] private Alien[] alienPrefabs;
    [SerializeField] private Transform[] spawnPoints;

    [SerializeField] private int quantidadeMinima = 3;
    [SerializeField] private int quantidadeMaxima = 7;

    [Header("Embarque")]
    [SerializeField] private Transform pontoEmbarque;

    private readonly List<Alien> aliensDoTurno = new();
    private readonly List<Alien> aliensDesativados = new();

    private float tempoRestante;
    private bool turnoFinalizando;

    public int Pontos { get; private set; }
    public int Dinheiro { get; private set; }

    private PlacementSystem placementSystem;

    private void Awake()
    {
        Instancia = this;

        placementSystem = FindFirstObjectByType<PlacementSystem>();

        TurnoAliensIniciado = false;
        TurnoAliensEncerrando = false;

        Pontos = 0;
        Dinheiro = 100;
    }

    private void Update()
    {
        if (TurnoAliensIniciado)
        {
            tempoRestante -= Time.deltaTime;
            tempoRestante = Mathf.Max(tempoRestante, 0f);

            AtualizarTimer();

            if (tempoRestante <= 0f)
                FinalizarTempoTurno();
        }

        VerificarFimTurno();
    }

    private void AtualizarTimer()
    {
        int minutos = Mathf.FloorToInt(tempoRestante / 60f);
        int segundos = Mathf.FloorToInt(tempoRestante % 60f);

        timerText.text = $"{minutos:00}:{segundos:00}";
    }

    private void FinalizarTempoTurno()
    {
        if (TurnoAliensEncerrando)
            return;

        Debug.Log("Tempo encerrado! Aliens indo para o embarque.");

        TurnoAliensIniciado = false;

        IniciarEmbarque();
    }

    public void IniciarTurnoAliens()
    {
        if (TurnoAliensIniciado || TurnoAliensEncerrando)
            return;

        placementSystem.StopPlacement();
        placementSystem.UiView(false);

        startTurnButton.SetActive(false);

        turnoFinalizando = false;
        TurnoAliensEncerrando = false;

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

    public bool TentarGastarDinheiro(int quantidade)
    {
        if (quantidade < 0 || Dinheiro < quantidade)
            return false;

        Dinheiro -= quantidade;

        OnDinheiroAlterado?.Invoke(Dinheiro);

        Debug.Log($"Dinheiro restante: {Dinheiro}");

        return true;
    }

    private void ConverterPontosEmDinheiro()
    {
        int moedasRecebidas = Pontos;

        Dinheiro += moedasRecebidas;

        Pontos = 0;

        OnDinheiroAlterado?.Invoke(Dinheiro);
        OnPontosAlterados?.Invoke(Pontos);

        Debug.Log($"Conversão realizada! Moedas recebidas: {moedasRecebidas}. Dinheiro total: {Dinheiro}");
    }

    private void InstanciarAliens()
    {
        foreach (Alien alien in aliensDesativados)
        {
            if (alien != null)
                Destroy(alien.gameObject);
        }

        aliensDesativados.Clear();
        aliensDoTurno.Clear();

        if (alienPrefabs.Length == 0 || spawnPoints.Length == 0)
        {
            Debug.LogWarning("Não existem prefabs ou pontos de spawn configurados!");
            return;
        }

        int quantidade = UnityEngine.Random.Range(
            quantidadeMinima,
            quantidadeMaxima + 1
        );

        for (int i = 0; i < quantidade; i++)
        {
            int prefabIndex = UnityEngine.Random.Range(0, alienPrefabs.Length);
            int spawnIndex = UnityEngine.Random.Range(0, spawnPoints.Length);

            Alien novoAlien = Instantiate(
                alienPrefabs[prefabIndex],
                spawnPoints[spawnIndex].position,
                spawnPoints[spawnIndex].rotation
            );

            aliensDoTurno.Add(novoAlien);
        }

        Debug.Log($"Foram instanciados {quantidade} aliens neste turno!");
    }

    private void IniciarEmbarque()
    {
        if (TurnoAliensEncerrando)
            return;

        TurnoAliensEncerrando = true;

        Debug.Log("Iniciando embarque dos aliens!");

        foreach (Alien alien in aliensDoTurno)
        {
            if (alien != null && !alien.EmbarqueConcluido)
            {
                alien.IniciarEmbarque(pontoEmbarque);
            }
        }

        VerificarFimTurno();
    }

    public void EncerrarTurnoAliens()
    {
        if (TurnoAliensEncerrando || turnoFinalizando)
            return;

        TurnoAliensIniciado = false;

        IniciarEmbarque();
    }

    public void EnviarAlienParaEmbarque(Alien alien)
    {
        if (alien == null || alien.EstaIndoParaEmbarque)
            return;

        alien.IrParaEmbarque(pontoEmbarque);
    }

    private void VerificarFimTurno()
    {
        if (turnoFinalizando || aliensDoTurno.Count == 0)
            return;

        bool todosEmbarcaram = aliensDoTurno.TrueForAll(
            alien => alien == null || alien.EmbarqueConcluido
        );

        if (todosEmbarcaram)
        {
            FinalizarTurnoAliens();
        }
    }

    private void FinalizarTurnoAliens()
    {
        if (turnoFinalizando)
            return;

        turnoFinalizando = true;

        TurnoAliensIniciado = false;
        TurnoAliensEncerrando = false;

        // Converte os pontos em moedas ao finalizar o turno.
        ConverterPontosEmDinheiro();

        foreach (Alien alien in aliensDoTurno)
        {
            if (alien != null)
            {
                alien.gameObject.SetActive(false);
                aliensDesativados.Add(alien);
            }
        }

        aliensDoTurno.Clear();

        startTurnButton.SetActive(true);
        placementSystem.UiView(true);

        Debug.Log("Todos os aliens embarcaram. Turno finalizado!");
    }
}
