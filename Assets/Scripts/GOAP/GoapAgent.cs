
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GoapAgent : MonoBehaviour
{

    // Lista de ações disponíveis para o agente.
    public List<GoapAction> actions = new List<GoapAction>();

    // Dicionário de subobjetivos e suas prioridades.
    public Dictionary<SubGoal, int> goals = new Dictionary<SubGoal, int>();

    // Ação atualmente em execução pelo agente.
    public GoapAction currentAction;

    // Fila de ações planejadas para alcançar o objetivo atual.
    public Queue<GoapAction> actionQueue;

    // Objetivo atual do agente.
    public SubGoal currentGoal;

    // Planejador de ações do agente.
    public GoapPlanner planner;

    bool jaAvisouTentativa = false;
    bool jaAvisouExecucao = false;
    bool jaAvisouObjetivo = false;

    // Estados internos do agente.
    public WorldStates personalStates = new WorldStates();

    // Inventário do agente.
    public GoapInventory inventory = new GoapInventory();

    bool invoked = false;
    float distanceToTargetOffset = 3f;

    protected virtual void Start()
    {
        GoapAction[] availableActions = GetComponents<GoapAction>();

        foreach (GoapAction a in availableActions)
        {
            actions.Add(a);
        }
    }

    // Método que indica se o agente completou uma ação.
    void CompleteAction()
    {
        currentAction.performAction = false;
        currentAction.PostPerform();
        invoked = false;
        jaAvisouExecucao = false;
    }

    void Update()
    {
        if (!TurnManager.TurnoAliensIniciado)
            return;
        // Verifica se o agente está executando uma ação.
        if (currentAction != null && currentAction.performAction)
        {
            if (!jaAvisouExecucao)
            {
                Debug.Log($"O agente {gameObject.name} está executando a ação {currentAction.actionName}.");
                jaAvisouExecucao = true;
            }

            float distanceToTarget = Vector3.Distance(
                currentAction.target.transform.position,
                transform.position
            );

            if (currentAction.agent.hasPath && distanceToTarget < distanceToTargetOffset)
            {
                if (!invoked)
                {
                    Invoke("CompleteAction", currentAction.duration);
                    invoked = true;
                }
            }
            else if (currentAction.agent.destination != currentAction.target.transform.position)
            {
                currentAction.agent.SetDestination(currentAction.target.transform.position);
            }

            return;
        }

        if (planner == null || actionQueue == null)
        {
            if (!jaAvisouTentativa)
            {
                Debug.Log($"O agente {gameObject.name} está tentando criar um novo plano.");
                jaAvisouTentativa = true;
            }

            planner = new GoapPlanner();

            var sortedGoals = from entry in goals
                              orderby entry.Value descending
                              select entry;

            foreach (KeyValuePair<SubGoal, int> sg in sortedGoals)
            {
                actionQueue = planner.ActionPlan(
                    actions,
                    sg.Key.sgoals,
                    personalStates
                );

                if (actionQueue != null)
                {
                    currentGoal = sg.Key;
                    jaAvisouTentativa = false;
                    jaAvisouObjetivo = false;
                    break;
                }
            }
        }

        // Verifica se o objetivo foi alcançado.
        if (actionQueue != null && actionQueue.Count == 0)
        {
            if (!jaAvisouObjetivo)
            {
                Debug.Log($"O objetivo {currentGoal} foi alcançado.");
                jaAvisouObjetivo = true;
            }

            if (currentGoal.remove)
            {
                goals.Remove(currentGoal);
            }

            planner = null;
        }

        if (actionQueue != null && actionQueue.Count > 0)
        {
            currentAction = actionQueue.Dequeue();

            Debug.Log($"A ação {currentAction.actionName} foi retirada da fila para execução.");

            if (currentAction.PrePerform())
            {
                if (currentAction.target == null && currentAction.targetTag != "")
                {
                    GameObject target = GameObject.FindWithTag(currentAction.targetTag);

                    if (target != null)
                    {
                        currentAction.target = target;
                    }
                }

                if (currentAction.target != null)
                {
                    currentAction.performAction = true;
                    currentAction.agent.SetDestination(
                        currentAction.target.transform.position
                    );
                }
            }
            else
            {
                actionQueue = null;
            }
        }
    }
}
