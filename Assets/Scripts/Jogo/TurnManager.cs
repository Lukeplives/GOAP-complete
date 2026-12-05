
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public static bool TurnoAliensIniciado { get; private set; }
    [SerializeField] private GameObject startTurnButton;

    private void Awake()
    {
        TurnoAliensIniciado = false;
    }

    public void IniciarTurnoAliens()
    {
        TurnoAliensIniciado = true;
        startTurnButton.SetActive(false);

        Debug.Log("Turno dos aliens iniciado!");
    }
}
