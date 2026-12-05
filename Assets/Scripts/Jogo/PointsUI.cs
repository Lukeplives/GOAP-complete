using TMPro;
using UnityEngine;

public class PointsUI : MonoBehaviour
{
    [SerializeField] private TMP_Text pontosText;

    private TurnManager turnManager;

    private void Start()
    {
        turnManager = FindFirstObjectByType<TurnManager>();

        if (turnManager == null)
        {
            Debug.LogError("TurnManager não encontrado!");
            return;
        }

        turnManager.OnPontosAlterados += AtualizarPontuacao;

        // Atualiza a UI com a pontuação atual.
        AtualizarPontuacao(turnManager.Pontos);
    }

    private void AtualizarPontuacao(int pontos)
    {
        pontosText.text = $"Pontos: {pontos}";
    }

    private void OnDestroy()
    {
        if (turnManager != null)
            turnManager.OnPontosAlterados -= AtualizarPontuacao;
    }
}
