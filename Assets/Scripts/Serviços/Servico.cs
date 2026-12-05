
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

    private TurnManager turnManager;

    public Alien reservadoPor;

    private void Awake()
    {
        turnManager = FindFirstObjectByType<TurnManager>();
    }

    // Estrutura para armazenar os valores de recuperação.
    private struct Recuperacao
    {
        public int biologia;
        public int felicidade;
        public int cansaco;

        public Recuperacao(int biologia, int felicidade, int cansaco)
        {
            this.biologia = biologia;
            this.felicidade = felicidade;
            this.cansaco = cansaco;
        }
    }

    public bool EstaDisponivel(Alien alien)
    {
        return reservadoPor == null || reservadoPor == alien;
    }

    // Executa a utilização do serviço.
    public bool Use(Alien alien)
    {
        if (alien == null || !EstaDisponivel(alien))
            return false;

        if (alien.JaUtilizouServico(this))
            return false;

        // Verifica se o alien pode utilizar esse serviço.
        if (!PodeUsarServico(alien))
            return false;

        // Recupera os atributos do alien.
        Recuperacao recuperacao = ObterRecuperacao(alien.especie);

        alien.AplicarRecuperacao(
            recuperacao.biologia,
            recuperacao.felicidade,
            recuperacao.cansaco
        );

        // Calcula e adiciona os pontos.
        int pontos = CalcularPontos(alien);

        if (turnManager != null)
        {
            turnManager.AdicionarPontos(pontos);
        }

        // Registra o serviço como utilizado.
        alien.RegistrarServicoUtilizado(this);

        Liberar(alien);

        Debug.Log(
            $"{alien.especie} utilizou {tipo} e recebeu {pontos} pontos!"
        );

        return true;
    }

    // Verifica se o serviço é permitido para a espécie.
    private bool PodeUsarServico(Alien alien)
    {
        bool servicoGenerico =
            tipo == TipoServico.MaquinaVendas ||
            tipo == TipoServico.Banco ||
            tipo == TipoServico.MaquinaEngrenagens;

        if (servicoGenerico)
            return true;

        switch (alien.especie)
        {
            case Especie.Planta:
                return tipo == TipoServico.Botanica;

            case Especie.Fogo:
                return tipo == TipoServico.PocoMagma;

            case Especie.Geleia:
                return tipo == TipoServico.BanheiraSlime;
        }

        return false;
    }

    // Determina a pontuação recebida.
    private int CalcularPontos(Alien alien)
    {
        // Construção própria.
        if (!EhServicoGenerico())
            return 3;

        // Serviço genérico preferido.
        if (alien.ObterServicoGenericoPreferido() == tipo)
            return 2;

        // Serviço genérico comum.
        return 1;
    }

    private bool EhServicoGenerico()
    {
        return tipo == TipoServico.MaquinaVendas ||
               tipo == TipoServico.Banco ||
               tipo == TipoServico.MaquinaEngrenagens;
    }

    // Consulta os valores da tabela de recuperação.
    private Recuperacao ObterRecuperacao(Especie especie)
    {
        switch (especie)
        {
            case Especie.Planta:
                return RecuperacaoPlanta();

            case Especie.Fogo:
                return RecuperacaoFogo();

            case Especie.Geleia:
                return RecuperacaoGeleia();
        }

        return new Recuperacao(0, 0, 0);
    }

    private Recuperacao RecuperacaoPlanta()
    {
        switch (tipo)
        {
            case TipoServico.Botanica:
                return new Recuperacao(30, 40, 10);

            case TipoServico.PocoMagma:
            case TipoServico.BanheiraSlime:
                return new Recuperacao(0, 0, 0);

            case TipoServico.MaquinaVendas:
                return new Recuperacao(5, 15, 5);

            case TipoServico.Banco:
                return new Recuperacao(0, 5, 10);

            case TipoServico.MaquinaEngrenagens:
                return new Recuperacao(5, 5, 2);
        }

        return new Recuperacao(0, 0, 0);
    }

    private Recuperacao RecuperacaoFogo()
    {
        switch (tipo)
        {
            case TipoServico.Botanica:
            case TipoServico.BanheiraSlime:
                return new Recuperacao(0, 0, 0);

            case TipoServico.PocoMagma:
                return new Recuperacao(60, 50, 5);

            case TipoServico.MaquinaVendas:
                return new Recuperacao(2, 5, 5);

            case TipoServico.Banco:
                return new Recuperacao(0, 5, 15);

            case TipoServico.MaquinaEngrenagens:
                return new Recuperacao(5, 5, 2);
        }

        return new Recuperacao(0, 0, 0);
    }

    private Recuperacao RecuperacaoGeleia()
    {
        switch (tipo)
        {
            case TipoServico.Botanica:
            case TipoServico.PocoMagma:
                return new Recuperacao(0, 0, 0);

            case TipoServico.BanheiraSlime:
                return new Recuperacao(50, 30, 15);

            case TipoServico.MaquinaVendas:
                return new Recuperacao(2, 5, 5);

            case TipoServico.Banco:
                return new Recuperacao(0, 5, 10);

            case TipoServico.MaquinaEngrenagens:
                return new Recuperacao(0, 15, 10);
        }

        return new Recuperacao(0, 0, 0);
    }

    public bool Reservar(Alien alien)
    {
        if (!EstaDisponivel(alien))
            return false;

        reservadoPor = alien;
        return true;
    }

    public void Liberar(Alien alien)
    {
        if (reservadoPor == alien)
            reservadoPor = null;
    }
}
