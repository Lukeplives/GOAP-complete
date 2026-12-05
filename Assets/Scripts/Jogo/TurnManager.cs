
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public static bool TurnoAliensIniciado { get; private set; }

    private void Awake()
    {
        TurnoAliensIniciado = false;
    }

    public void IniciarTurnoAliens()
    {
        TurnoAliensIniciado = true;

        Debug.Log("Turno dos aliens iniciado!");
    }
}
