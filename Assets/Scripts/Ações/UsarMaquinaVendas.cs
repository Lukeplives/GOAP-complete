
using UnityEngine;

public class UsarMaquinaVendas : UsarServico
{
    protected override Servico.TipoServico TipoDoServico()
    {
        return Servico.TipoServico.MaquinaVendas;
    }
}
