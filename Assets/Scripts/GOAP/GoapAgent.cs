
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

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

        GoapAction acaoConcluida = currentAction;

        if (acaoConcluida == null)
        {
            Debug.LogError("CurrentAction está nula!");
            return;
        }


        acaoConcluida.performAction = false;

        bool sucesso = acaoConcluida.PostPerform();

        currentAction = null;

        invoked = false;
        jaAvisouExecucao = false;

        if (!sucesso)
        {
            Debug.LogWarning(
                $"{gameObject.name} não conseguiu concluir a ação."
            );

            actionQueue = null;
            planner = null;
        }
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
            Debug.Log(
                $"O agente {gameObject.name} está executando a ação {currentAction.actionName}."
            );

            jaAvisouExecucao = true;
        }

        NavMeshAgent nav = currentAction.agent;

        // Verifica se existem referências válidas.
        if (currentAction.target == null || nav == null)
        {
            Debug.LogError("Ação sem destino ou NavMeshAgent!");
            CancelarAcaoAtual();
            return;
        }

        if (!nav.isOnNavMesh)
        {
            Debug.LogWarning($"{gameObject.name} não está em uma NavMesh!");
            CancelarAcaoAtual();
            return;
        }

        // Aguarda o cálculo do caminho.
        if (nav.pathPending)
        {
            Debug.Log($"[{gameObject.name}] Ainda calculando caminho.");
            return;
        }

        Debug.Log(
            $"{gameObject.name} | " +
            $"Ação: {currentAction.actionName} | " +
            $"Destino: {currentAction.target.name} | " +
            $"HasPath: {nav.hasPath} | " +
            $"PathStatus: {nav.pathStatus} | " +
            $"RemainingDistance: {nav.remainingDistance} | " +
            $"StoppingDistance: {nav.stoppingDistance}"
        );

        // Debug somente quando existe algum problema no caminho.
        if (nav.pathStatus != NavMeshPathStatus.PathComplete)
        {
            Debug.LogWarning(
                $"{gameObject.name} | " +
                $"Ação: {currentAction.actionName} | " +
                $"Destino: {currentAction.target.name} | " +
                $"HasPath: {nav.hasPath} | " +
                $"PathPending: {nav.pathPending} | " +
                $"PathStatus: {nav.pathStatus} | " +
                $"RemainingDistance: {nav.remainingDistance}"
            );

            if (nav.pathStatus == NavMeshPathStatus.PathInvalid ||
                nav.pathStatus == NavMeshPathStatus.PathPartial)
            {
                CancelarAcaoAtual();
                return;
            }
        }

        // Verifica se chegou ao destino.
        bool chegouAoDestino =
            nav.hasPath &&
            nav.remainingDistance <= nav.stoppingDistance + 0.1f;

        // Caso já esteja próximo do destino e não tenha caminho ativo.
        if (!nav.hasPath &&
            Vector3.Distance(
                transform.position,
                currentAction.target.transform.position
            ) <= nav.stoppingDistance + 0.2f)
        {
            chegouAoDestino = true;
        }

        if (chegouAoDestino)
        {
            if (!invoked)
            {
                Invoke(nameof(CompleteAction), currentAction.duration);
                invoked = true;
            }
        }

        return;

        }
        if (planner == null || actionQueue == null)
        {
            planner = new GoapPlanner();

            // Garante que não exista uma fila antiga.
            actionQueue = null;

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

            if (actionQueue == null)
            {
                Alien alien = GetComponent<Alien>();

                if (alien != null && !alien.EstaIndoParaEmbarque)
                {
                    Debug.Log(
                        $"{gameObject.name} não possui mais objetivos ou serviços úteis. Indo para embarque."
                    );

                    TurnManager.Instancia.EnviarAlienParaEmbarque(alien);
                }

                return;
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

            if (currentGoal != null && currentGoal.remove)
            {
                goals.Remove(currentGoal);
            }

            // Limpa o objetivo atual.
            currentGoal = null;

            // Descarta a fila antiga.
            actionQueue = null;

            // Obriga o GOAP a planejar novamente.
            planner = null;

            return;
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

    public bool IniciarAcaoForcada(GoapAction action)
    {
        if (action == null || !action.ActionIsAchievable())
            return false;

        // Cancela uma possível conclusão pendente.
        CancelInvoke(nameof(CompleteAction));

        // Libera uma reserva de serviço anterior.
        if (currentAction is UsarServico usarServico)
        {
            usarServico.CancelarReserva();
        }

        // Interrompe o planejamento anterior.
        if (currentAction != null)
            currentAction.performAction = false;

        actionQueue = null;
        planner = null;

        invoked = false;
        jaAvisouExecucao = false;

        currentAction = action;

        if (!currentAction.PrePerform())
        {
            currentAction = null;
            return false;
        }

        currentAction.performAction = true;

        currentAction.agent.SetDestination(
            currentAction.target.transform.position
        );

        return true;
    }

    private void CancelarAcaoAtual()
    {
        CancelInvoke(nameof(CompleteAction));

        if (currentAction is UsarServico usarServico)
        {
            usarServico.CancelarReserva();
        }

        if (currentAction != null)
            currentAction.performAction = false;

        currentAction = null;
        actionQueue = null;
        planner = null;

        invoked = false;
        jaAvisouExecucao = false;

        GetComponent<NavMeshAgent>().ResetPath();
    }
    
}
