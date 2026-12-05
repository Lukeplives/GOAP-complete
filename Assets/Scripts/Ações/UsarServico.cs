
using UnityEngine;

public abstract class UsarServico : GoapAction
{
    [System.Serializable]
    public class Recuperacao
    {
        public int biologia;
        public int felicidade;
        public int cansaco;
    }

    [Header("Recuperação por espécie")]
    public Recuperacao planta = new Recuperacao();
    public Recuperacao fogo = new Recuperacao();
    public Recuperacao geleia = new Recuperacao();

    private Alien alien;
    private Servico servicoReservado;

    protected virtual void Start()
    {
        alien = GetComponent<Alien>();
        actionName = GetType().Name;
    }

    private Recuperacao ObterRecuperacao()
    {
        switch (alien.especie)
        {
            case Alien.Especie.Planta:
                return planta;

            case Alien.Especie.Fogo:
                return fogo;

            case Alien.Especie.Geleia:
                return geleia;

            default:
                return null;
        }
    }

    public int ContarServicosDisponiveis()
    {
        if (alien == null)
            alien = GetComponent<Alien>();

        if (alien == null)
            return 0;

        return alien.ContarServicosDisponiveis(TipoDoServico());
    }

    public override bool ActionIsAchievable()
    {
        if (alien == null)
            alien = GetComponent<Alien>();

        if (alien == null)
            return false;

        if (alien.EncontrarServicoDisponivel(TipoDoServico()) == null)
            return false;

        Recuperacao valores = ObterRecuperacao();

        if (valores == null)
            return false;

        return
            (alien.biologia < Alien.VALOR_MAXIMO && valores.biologia > 0) ||
            (alien.felicidade < Alien.VALOR_MAXIMO && valores.felicidade > 0) ||
            (alien.cansaco < Alien.VALOR_MAXIMO && valores.cansaco > 0);
    }

    public override bool PrePerform()
    {
        if (alien == null)
            alien = GetComponent<Alien>();

        if (alien == null)
            return false;

        servicoReservado = alien.EncontrarServicoDisponivel(TipoDoServico());

        if (servicoReservado == null)
            return false;

        if (!servicoReservado.Reservar(alien))
        {
            servicoReservado = null;
            return false;
        }

        target = servicoReservado.gameObject;

        return true;
    }

    public override bool PostPerform()
    {
        if (alien == null || servicoReservado == null)
            return false;

        try
        {
            alien.RegistrarServicoUtilizado(servicoReservado);

            Recuperacao valores = ObterRecuperacao();

            if (valores == null)
                return false;

            alien.AplicarRecuperacao(
                valores.biologia,
                valores.felicidade,
                valores.cansaco
            );

            return true;
        }
        finally
        {
            servicoReservado.Liberar(alien);
            servicoReservado = null;
            target = null;
        }
    }

    private void OnDisable()
    {
        if (servicoReservado != null && alien != null)
        {
            servicoReservado.Liberar(alien);
            servicoReservado = null;
        }
    }

    protected abstract Servico.TipoServico TipoDoServico();
}
