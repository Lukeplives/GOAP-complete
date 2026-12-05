using UnityEngine;
public class UsarBotanica : UsarServico
{
    protected override Servico.TipoServico TipoDoServico()
    {
        return Servico.TipoServico.Botanica;
    }
}
