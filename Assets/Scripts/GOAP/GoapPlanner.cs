
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GoapPlanner
{
    public Queue<GoapAction> ActionPlan(
        List<GoapAction> actions,
        Dictionary<string, int> goal,
        WorldStates worldStates)
    {
        List<GoapAction> usableActions = new List<GoapAction>();

        foreach (GoapAction action in actions)
        {
            if (action.ActionIsAchievable())
            {
                usableActions.Add(action);
            }
        }

        Dictionary<string, int> currentState =
            new Dictionary<string, int>(
                GoapWorld.Instance.GetWorldStates().GetStates()
            );

        // Adiciona os atributos atuais do alien.
        foreach (KeyValuePair<string, int> state in worldStates.GetStates())
        {
            currentState[state.Key] = state.Value;
        }

        // Guarda quantas utilizações cada ação possui disponíveis.
        Dictionary<GoapAction, int> usosDisponiveis =
            new Dictionary<GoapAction, int>();

        foreach (GoapAction action in usableActions)
        {
            if (action is UsarServico usarServico)
            {
                usosDisponiveis[action] =
                    usarServico.ContarServicosDisponiveis();
            }
        }

        Queue<GoapAction> queue = new Queue<GoapAction>();

        bool encontrouAcao = true;

        // Continua enquanto existir alguma ação útil.
        while (encontrouAcao)
        {
            encontrouAcao = false;

            GoapAction melhorAcao = null;
            Dictionary<string, int> melhorEstado = null;

            int melhorRecuperacao = 0;

            foreach (GoapAction action in usableActions)
            {
                // Verifica quantas utilizações ainda existem.
                if (action is UsarServico)
                {
                    if (!usosDisponiveis.ContainsKey(action) ||
                        usosDisponiveis[action] <= 0)
                    {
                        continue;
                    }
                }

                if (!action.ActionIsAchievableGiven(currentState))
                    continue;

                Dictionary<string, int> novoEstado =
                    new Dictionary<string, int>(currentState);

                int recuperacaoTotal = 0;

                foreach (KeyValuePair<string, int> effect in action.effectsDict)
                {
                    int valorAtual = novoEstado.ContainsKey(effect.Key)
                        ? novoEstado[effect.Key]
                        : 0;

                    int novoValor;

                    if (effect.Key == "Biologia" ||
                        effect.Key == "Felicidade" ||
                        effect.Key == "Cansaco")
                    {
                        novoValor = Mathf.Min(
                            valorAtual + effect.Value,
                            Alien.VALOR_MAXIMO
                        );

                        recuperacaoTotal += novoValor - valorAtual;
                    }
                    else
                    {
                        novoValor = effect.Value;
                    }

                    novoEstado[effect.Key] = novoValor;
                }

                // Ignora ações que não recuperam nenhum atributo.
                if (recuperacaoTotal <= 0)
                    continue;

                // Escolhe a ação que mais recupera atributos neste momento.
                if (recuperacaoTotal > melhorRecuperacao)
                {
                    melhorRecuperacao = recuperacaoTotal;
                    melhorAcao = action;
                    melhorEstado = novoEstado;
                }
            }

            // Se nenhuma ação consegue melhorar os atributos, encerra o plano.
            if (melhorAcao != null)
            {
                queue.Enqueue(melhorAcao);

                currentState = melhorEstado;

                if (melhorAcao is UsarServico)
                {
                    usosDisponiveis[melhorAcao]--;
                }

                encontrouAcao = true;
            }
        }

        if (queue.Count == 0)
        {
            Debug.Log("Nenhum serviço disponível consegue melhorar os atributos.");
            return null;
        }

        Debug.Log("Plano encontrado:");

        foreach (GoapAction action in queue)
        {
            Debug.Log("Fila - " + action.actionName);
        }

        return queue;
    }
}
