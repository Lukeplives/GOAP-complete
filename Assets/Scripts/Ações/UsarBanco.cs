
using UnityEngine;

public class UsarBanco : UsarServico
{
    protected override Servico.TipoServico TipoDoServico()
    {
        return Servico.TipoServico.Banco;
    }
}
