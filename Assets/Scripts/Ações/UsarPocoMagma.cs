using UnityEngine;

public class UsarPocoMagma : UsarServico
{
    protected override Servico.TipoServico TipoDoServico()
    {
        return Servico.TipoServico.PocoMagma;
    }
}