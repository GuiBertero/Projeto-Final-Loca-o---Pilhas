
using System;
using System.Collections.Generic;
using System.Linq;

public class Empresa
{
    public List<TipoEquipamento> tipos;
    public List<Cliente> clientes;
    public List<Contrato> contratos;

    private int proximoContrato;

    public Empresa()
    {
        tipos = new List<TipoEquipamento>();
        clientes = new List<Cliente>();
        contratos = new List<Contrato>();
        proximoContrato = 1;
    }

    // Cadastrar tipo de equipamento

    public bool cadastrarTipo(TipoEquipamento tipo)
    {
        if (tipos.Any(t => t.id == tipo.id))
            return false;

        tipos.Add(tipo);
        return true;
    }

    // Pesquisar tipo

    public TipoEquipamento pesquisarTipo(int id)
    {
        return tipos.FirstOrDefault(t => t.id == id);
    }

    // Cadastrar equipamento

    public bool cadastrarEquipamento(Equipamento equipamento,
                                     int idTipo)
    {
        TipoEquipamento tipo = pesquisarTipo(idTipo);

        if (tipo == null)
            return false;

        foreach (TipoEquipamento t in tipos)
        {
            if (t.itens.Any(e => e.patrimonio == equipamento.patrimonio))
                return false;
        }

        if (contratos.Any(c =>
            c.itensLiberados.Any(e =>
                e.patrimonio == equipamento.patrimonio)))
            return false;

        equipamento.tipo = tipo;
        equipamento.avariado = false;

        tipo.adicionarItem(equipamento);

        return true;
    }

    // Pesquisar cliente pelo documento

    public Cliente pesquisarCliente(string documento)
    {
        return clientes.FirstOrDefault(c =>
            c.documento == documento);
    }

    // Registrar contrato

    public Contrato registrarContrato(Cliente cliente,
                                      DateTime saida,
                                      DateTime retorno)
    {
        if (cliente == null || retorno.Date < saida.Date)
            return null;

        Cliente clienteCadastrado = pesquisarCliente(cliente.documento);

        if (clienteCadastrado == null)
        {
            cliente.id = clientes.Count + 1;
            clientes.Add(cliente);
        }
        else
        {
            cliente = clienteCadastrado;
        }

        Contrato contrato = new Contrato();

        contrato.id = proximoContrato++;
        contrato.cliente = cliente;
        contrato.dataSaida = saida;
        contrato.dataRetorno = retorno;

        contratos.Add(contrato);

        return contrato;
    }

    // Adicionar solicitação ao contrato

    public bool adicionarSolicitacao(int idContrato,
                                     int idTipo,
                                     int quantidade)
    {
        Contrato contrato = pesquisarContrato(idContrato);
        TipoEquipamento tipo = pesquisarTipo(idTipo);

        if (contrato == null || tipo == null ||
            contrato.liberado || quantidade <= 0)
            return false;

        Solicitacao existente = contrato.solicitacoes
            .FirstOrDefault(s => s.tipo.id == idTipo);

        if (existente != null)
        {
            existente.quantidade += quantidade;
        }
        else
        {
            contrato.solicitacoes.Add(
                new Solicitacao(tipo, quantidade));
        }

        return true;
    }

    // Pesquisar contrato

    public Contrato pesquisarContrato(int id)
    {
        return contratos.FirstOrDefault(c => c.id == id);
    }

    // Liberar contrato

    public bool liberarContrato(int idContrato)
    {
        Contrato contrato = pesquisarContrato(idContrato);

        if (contrato == null || contrato.liberado ||
            contrato.solicitacoes.Count == 0)
            return false;

        // Primeiro verifica se existe estoque suficiente

        foreach (Solicitacao solicitacao in contrato.solicitacoes)
        {
            if (solicitacao.tipo.itens.Count < solicitacao.quantidade)
                return false;
        }

        // Retira os equipamentos das filas e coloca na pilha

        foreach (Solicitacao solicitacao in contrato.solicitacoes)
        {
            for (int i = 0; i < solicitacao.quantidade; i++)
            {
                Equipamento equipamento =
                    solicitacao.tipo.retirarItem();

                contrato.itensLiberados.Push(equipamento);
            }
        }

        contrato.liberado = true;

        return true;
    }

    // Listar contratos pendentes

    public void listarContratos()
    {
        foreach (Contrato contrato in contratos)
        {
            if (!contrato.liberado)
            {
                Console.WriteLine("-------------------------");
                Console.WriteLine("Contrato: " + contrato.id);
                Console.WriteLine("Cliente: " + contrato.cliente.nome);
                Console.WriteLine("Saida: " + contrato.dataSaida.ToShortDateString());
                Console.WriteLine("Retorno: " + contrato.dataRetorno.ToShortDateString());

                foreach (Solicitacao solicitacao in contrato.solicitacoes)
                {
                    Console.WriteLine(
                        solicitacao.tipo.nome + " - Quantidade: " +
                        solicitacao.quantidade);
                }
            }
        }
    }

    // Listar contratos liberados

    public void listarContratosLiberados()
    {
        foreach (Contrato contrato in contratos)
        {
            if (contrato.liberado)
            {
                Console.WriteLine("-------------------------");
                Console.WriteLine("Contrato: " + contrato.id);
                Console.WriteLine("Cliente: " + contrato.cliente.nome);
                Console.WriteLine("Itens restantes: " +
                                  contrato.itensLiberados.Count);

                foreach (Equipamento equipamento in contrato.itensLiberados)
                {
                    Console.WriteLine(
                        "Patrimonio: " + equipamento.patrimonio +
                        " - Tipo: " + equipamento.tipo.nome);
                }
            }
        }
    }

    // Devolver equipamentos

    public bool devolverContrato(int idContrato)
    {
        Contrato contrato = pesquisarContrato(idContrato);

        if (contrato == null || !contrato.liberado)
            return false;

        decimal valorTotal = 0;

        // Calcula a quantidade de diarias

        int diarias = (contrato.dataRetorno.Date -
                       contrato.dataSaida.Date).Days;

        if (diarias == 0)
            diarias = 1;

        Console.WriteLine("\n===== DEVOLUCAO =====");

        // Retira os equipamentos na ordem da pilha

        while (contrato.itensLiberados.Count > 0)
        {
            Equipamento equipamento = contrato.itensLiberados.Pop();

            Console.WriteLine("-------------------------");
            Console.WriteLine("Patrimonio: " + equipamento.patrimonio);
            Console.WriteLine("Tipo: " + equipamento.tipo.nome);

            Console.Write("Equipamento esta avariado? (S/N): ");
            string resposta = Console.ReadLine().ToUpper();

            if (resposta == "S")
            {
                equipamento.avariado = true;

                Console.WriteLine("Equipamento retirado de circulacao!");
            }
            else
            {
                equipamento.avariado = false;

                // Volta para o final da fila

                equipamento.tipo.adicionarItem(equipamento);

                Console.WriteLine("Equipamento voltou ao estoque!");
            }

            valorTotal += equipamento.tipo.valorDiaria * diarias;
        }

        Console.WriteLine("\n===== VALOR DA LOCACAO =====");
        Console.WriteLine("Contrato: " + contrato.id);
        Console.WriteLine("Cliente: " + contrato.cliente.nome);
        Console.WriteLine("Diarias: " + diarias);
        Console.WriteLine("Valor total: R$ " +
                          valorTotal.ToString("N2"));

        // Remove o contrato apos a devolucao completa

        contratos.Remove(contrato);

        return true;
    }
}
