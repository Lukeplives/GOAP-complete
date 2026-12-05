
using UnityEngine;

public class Servico : MonoBehaviour
{
    public enum TipoServico
    {
        Botanica,
        PocoMagma,
        BanheiraSlime,
        MaquinaVendas,
        Banco,
        MaquinaEngrenagens
    }

    [Header("Identificação do Serviço")]
    public TipoServico tipo;

    // Alien que reservou este serviço.
    public Alien reservadoPor;

    // Verifica se o serviço está disponível para reserva.
    public bool EstaDisponivel(Alien alien)
    {
        return reservadoPor == null || reservadoPor == alien;
    }

    // Reserva o serviço para um alien.
    public bool Reservar(Alien alien)
    {
        if (!EstaDisponivel(alien))
            return false;

        reservadoPor = alien;
        return true;
    }

    // Libera a reserva se ela pertencer ao alien informado.
    public void Liberar(Alien alien)
    {
        if (reservadoPor == alien)
            reservadoPor = null;
    }
}
