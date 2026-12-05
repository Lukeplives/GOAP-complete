
using System.Collections.Generic;
using UnityEngine;

public class Alien : GoapAgent
{
    public enum Especie
    {
        Planta,
        Fogo,
        Geleia
    }

    [Header("Identificação")]
    public Especie especie;

    [Header("Atributos")]
    public int biologia = 50;
    public int felicidade = 50;
    public int cansaco = 50;

    public const int VALOR_MAXIMO = 100;

    // Histórico individual de serviços utilizados.
    private HashSet<int> servicosUtilizados = new HashSet<int>();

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
            $"Cansaço: {personalStates.GetStates()["Cansaco"]}"
        );

        SubGoal objetivo = new SubGoal("Biologia", 100, true);

        objetivo.sgoals.Add("Felicidade", 100);
        objetivo.sgoals.Add("Cansaco", 100);

        goals.Add(objetivo, 1);
    }

    // Procura um serviço disponível do tipo desejado.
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

    // Conta quantos serviços daquele tipo ainda estão disponíveis.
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

    // Registra o serviço como utilizado por este alien.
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
            $"Cansaço: {this.cansaco}"
        );
    }
}
