
using System.Collections.Generic;
using UnityEngine;

public class Alien : GoapAgent
{


    [Header("Identifica��o")]
    public Especie especie;

    [Header("Atributos")]
    public int biologia = 50;
    public int felicidade = 50;
    public int cansaco = 50;

    public const int VALOR_MAXIMO = 100;

    // Hist�rico individual de servi�os utilizados.
    private HashSet<int> servicosUtilizados = new HashSet<int>();

    [Header("Embarque")]
    public Transform DestinoEmbarque { get; private set; }

    public bool EmbarqueSolicitado { get; private set; }

    public bool EmbarqueConcluido { get; private set; }
    public bool EstaIndoParaEmbarque { get; private set; }

    protected override void Start()
    {
        base.Start();

        personalStates.SetState("Biologia", biologia);
        personalStates.SetState("Felicidade", felicidade);
        personalStates.SetState("Cansaco", cansaco);

        Debug.Log(
            $"Alien: {especie} | " +
            $"Biologia: {personalStates.GetStates()["Biologia"]} | " +
            $"Felicidade: {personalStates.GetStates()["Felicidade"]} | " +
            $"Cansa�o: {personalStates.GetStates()["Cansaco"]}"
        );

        SubGoal objetivo = new SubGoal("Biologia", 100, true);

        objetivo.sgoals.Add("Felicidade", 100);
        objetivo.sgoals.Add("Cansaco", 100);

        goals.Add(objetivo, 1);
    }

    // Procura um servi�o dispon�vel do tipo desejado.
    public Servico EncontrarServicoDisponivel(Servico.TipoServico tipo)
    {
        Servico[] servicos = FindObjectsByType<Servico>(
            FindObjectsSortMode.None
        );

        foreach (Servico servico in servicos)
        {
            if (servico != null &&
                servico.tipo == tipo &&
                !servicosUtilizados.Contains(servico.GetInstanceID()) &&
                servico.EstaDisponivel(this))
            {
                return servico;
            }
        }

        return null;
    }

    // Conta quantos servi�os daquele tipo ainda est�o dispon�veis.
    public int ContarServicosDisponiveis(Servico.TipoServico tipo)
    {
        Servico[] servicos = FindObjectsByType<Servico>(
            FindObjectsSortMode.None
        );

        int quantidade = 0;

        foreach (Servico servico in servicos)
        {
            if (servico != null &&
                servico.tipo == tipo &&
                !servicosUtilizados.Contains(servico.GetInstanceID()) &&
                servico.EstaDisponivel(this))
            {
                quantidade++;
            }
        }

        return quantidade;
    }

    // Registra o servi�o como utilizado por este alien.
    public void RegistrarServicoUtilizado(Servico servico)
    {
        if (servico != null)
        {
            servicosUtilizados.Add(servico.GetInstanceID());
        }
    }

    public void AplicarRecuperacao(int biologia, int felicidade, int cansaco)
    {
        this.biologia = Mathf.Min(this.biologia + biologia, VALOR_MAXIMO);
        this.felicidade = Mathf.Min(this.felicidade + felicidade, VALOR_MAXIMO);
        this.cansaco = Mathf.Min(this.cansaco + cansaco, VALOR_MAXIMO);

        personalStates.SetState("Biologia", this.biologia);
        personalStates.SetState("Felicidade", this.felicidade);
        personalStates.SetState("Cansaco", this.cansaco);

        Debug.Log(
            $"{gameObject.name} | " +
            $"Biologia: {this.biologia} | " +
            $"Felicidade: {this.felicidade} | " +
            $"Cansa�o: {this.cansaco}"
        );
    }

    public bool JaUtilizouServico(Servico servico)
    {
        return servicosUtilizados.Contains(servico.GetInstanceID());
    }

    public Servico.TipoServico? ObterServicoGenericoPreferido()
    {
        switch (especie)
        {
            case Especie.Planta:
                return Servico.TipoServico.MaquinaVendas;

            case Especie.Geleia:
                return Servico.TipoServico.MaquinaEngrenagens;

            case Especie.Fogo:
                return Servico.TipoServico.Banco; // Preferência ainda não definida
        }

        return null;
    }
    public void IniciarEmbarque(Transform destino)
    {
        DestinoEmbarque = destino;
        EmbarqueSolicitado = true;

        Debug.Log($"{gameObject.name} recebeu ordem de embarque!");
    }

    public void ConfirmarEmbarque()
    {
        EmbarqueConcluido = true;

        Debug.Log($"{gameObject.name} chegou ao embarque!");
    }

    public void IrParaEmbarque(Transform destino)
    {
        if (EstaIndoParaEmbarque)
            return;

        IrParaEmbarque acao = GetComponent<IrParaEmbarque>();

        if (acao == null)
            return;

        acao.DefinirDestino(destino);

        GoapAgent agente = GetComponent<GoapAgent>();

        if (agente.IniciarAcaoForcada(acao))
        {
            EstaIndoParaEmbarque = true;
        }
    }

    private void IniciarEmbarqueGOAP(GoapAction acao)
    {
        GetComponent<GoapAgent>().IniciarAcaoForcada(acao);
    }

}

    public enum Especie
    {
        Planta,
        Fogo,
        Geleia
    }
