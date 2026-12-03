
using System;
using System.Collections.Generic;

public class Contrato
{
    public int id;
    public Cliente cliente;
    public DateTime dataSaida;
    public DateTime dataRetorno;

    public List<Solicitacao> solicitacoes;
    public Stack<Equipamento> itensLiberados;

    public bool liberado;

    public Contrato()
    {
        solicitacoes = new List<Solicitacao>();
        itensLiberados = new Stack<Equipamento>();
        liberado = false;
    }
}
