using UnityEngine;

public class UsarBanheiraSlime : UsarServico
{
    protected override Servico.TipoServico TipoDoServico()
    {
        return Servico.TipoServico.BanheiraSlime;
    }
}