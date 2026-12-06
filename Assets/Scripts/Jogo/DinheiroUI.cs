using TMPro;
using UnityEngine;

public class DinheiroUI : MonoBehaviour
{
    [SerializeField] private TMP_Text textoDinheiro;

    private void Start()
    {
        TurnManager turnManager = TurnManager.Instancia;

        if (turnManager == null)
        {
            Debug.LogError("TurnManager não encontrado!");
            return;
        }

        turnManager.OnDinheiroAlterado += AtualizarDinheiro;

        AtualizarDinheiro(turnManager.Dinheiro);
    }

    private void OnDestroy()
    {
        if (TurnManager.Instancia != null)
            TurnManager.Instancia.OnDinheiroAlterado -= AtualizarDinheiro;
    }

    private void AtualizarDinheiro(int valor)
    {
        textoDinheiro.text = $"Moedas: {valor}";
    }
}