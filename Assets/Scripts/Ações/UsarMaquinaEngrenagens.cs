using UnityEngine;

public class UsarMaquinaEngrenagens : UsarServico
{
    protected override Servico.TipoServico TipoDoServico()
    {
        return Servico.TipoServico.MaquinaEngrenagens;
    }
}