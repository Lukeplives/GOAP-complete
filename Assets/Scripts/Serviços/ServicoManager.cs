
using System.Collections.Generic;
using UnityEngine;

public class ServicoManager : MonoBehaviour
{
    public static ServicoManager Instance;

    private List<Servico> servicos = new List<Servico>();

    private void Awake()
    {
        Instance = this;
        AtualizarServicos();
    }

    public void AtualizarServicos()
    {
        servicos.Clear();

        Servico[] encontrados = FindObjectsByType<Servico>(
            FindObjectsSortMode.None
        );

        servicos.AddRange(encontrados);
    }

    public Servico EncontrarServico(Servico.TipoServico tipo)
    {
        AtualizarServicos();

      
        foreach (Servico servico in servicos)
        {
            if (servico != null && servico.tipo == tipo)
            {
                return servico;
            }
        }

        return null;
    }
}
