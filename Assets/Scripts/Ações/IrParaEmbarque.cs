
using UnityEngine;

public class IrParaEmbarque : GoapAction
{
    private Transform pontoEmbarque;

    public void DefinirDestino(Transform destino)
    {
        pontoEmbarque = destino;
    }

    public override bool ActionIsAchievable()
    {
        return pontoEmbarque != null;
    }

    public override bool PrePerform()
    {
        if (pontoEmbarque == null)
            return false;

        target = pontoEmbarque.gameObject;

        return true;
    }

    public override bool PostPerform()
    {
        Debug.Log($"{gameObject.name} embarcou!");

        // Desativa o alien depois de chegar.
        gameObject.SetActive(false);

        return true;
    }
}
