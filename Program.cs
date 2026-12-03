
using System;

class Program
{
    static Empresa empresa = new Empresa();

    static void Main(string[] args)
    {
        int opcao;

        do
        {
            Console.WriteLine("\n===== SISTEMA DE LOCACAO =====");
            Console.WriteLine("1 - Cadastrar tipo de equipamento");
            Console.WriteLine("2 - Consultar tipo de equipamento");
            Console.WriteLine("3 - Cadastrar equipamento");
            Console.WriteLine("4 - Registrar contrato de locacao");
            Console.WriteLine("5 - Consultar contratos");
            Console.WriteLine("6 - Liberar contrato");
            Console.WriteLine("7 - Consultar contratos liberados");
            Console.WriteLine("8 - Devolver equipamentos");
            Console.WriteLine("0 - Sair");
            Console.Write("Opcao: ");

            opcao = LerInt();

            switch (opcao)
            {
                case 1:
                    CadastrarTipo();
                    break;

                case 2:
                    ConsultarTipo();
                    break;

                case 3:
                    CadastrarEquipamento();
                    break;

                case 4:
                    RegistrarContrato();
                    break;

                case 5:
                    empresa.listarContratos();
                    break;

                case 6:
                    LiberarContrato();
                    break;

                case 7:
                    empresa.listarContratosLiberados();
                    break;

                case 8:
                    DevolverEquipamentos();
                    break;

                case 0:
                    Console.WriteLine("Sistema encerrado!");
                    break;

                default:
                    Console.WriteLine("Opcao invalida!");
                    break;
            }

        } while (opcao != 0);
    }

    static int LerInt()
    {
        int valor;

        while (!int.TryParse(Console.ReadLine(), out valor))
        {
            Console.Write("Digite um numero valido: ");
        }

        return valor;
    }

    static decimal LerDecimal()
    {
        decimal valor;

        while (!decimal.TryParse(Console.ReadLine(), out valor))
        {
            Console.Write("Digite um valor valido: ");
        }

        return valor;
    }

    static DateTime LerData()
    {
        DateTime data;

        while (!DateTime.TryParse(Console.ReadLine(), out data))
        {
            Console.Write("Digite uma data valida: ");
        }

        return data;
    }

    // 1 - Cadastrar tipo

    static void CadastrarTipo()
    {
        TipoEquipamento tipo = new TipoEquipamento();

        Console.Write("ID do tipo: ");
        tipo.id = LerInt();

        Console.Write("Nome: ");
        tipo.nome = Console.ReadLine();

        Console.Write("Valor da diaria: R$ ");
        tipo.valorDiaria = LerDecimal();

        if (tipo.valorDiaria <= 0)
        {
            Console.WriteLine("Valor invalido!");
            return;
        }

        if (empresa.cadastrarTipo(tipo))
            Console.WriteLine("Tipo cadastrado com sucesso!");
        else
            Console.WriteLine("ID ja cadastrado!");
    }

    // 2 - Consultar tipo

    static void ConsultarTipo()
    {
        Console.Write("ID do tipo: ");
        int id = LerInt();

        TipoEquipamento tipo = empresa.pesquisarTipo(id);

        if (tipo == null)
        {
            Console.WriteLine("Tipo nao encontrado!");
            return;
        }

        Console.WriteLine("\nNome: " + tipo.nome);
        Console.WriteLine("Valor da diaria: R$ " +
                          tipo.valorDiaria);

        Console.WriteLine("Equipamentos disponiveis:");

        if (tipo.itens.Count == 0)
        {
            Console.WriteLine("Nenhum equipamento disponivel.");
        }

        foreach (Equipamento equipamento in tipo.itens)
        {
            Console.WriteLine("Patrimonio: " +
                              equipamento.patrimonio);
            Console.WriteLine("Avariado: " +
                              equipamento.avariado);
        }

        Console.WriteLine("Quantidade disponivel: " +
                          tipo.itens.Count);
    }

    // 3 - Cadastrar equipamento

    static void CadastrarEquipamento()
    {
        Equipamento equipamento = new Equipamento();

        Console.Write("Numero do patrimonio: ");
        equipamento.patrimonio = LerInt();

        Console.Write("ID do tipo de equipamento: ");
        int idTipo = LerInt();

        if (empresa.cadastrarEquipamento(equipamento, idTipo))
            Console.WriteLine("Equipamento cadastrado!");
        else
            Console.WriteLine(
                "Nao foi possivel cadastrar. Verifique o tipo e o patrimonio.");
    }

    // 4 - Registrar contrato

    static void RegistrarContrato()
    {
        Console.WriteLine("\n===== DADOS DO CLIENTE =====");

        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        Console.Write("Documento: ");
        string documento = Console.ReadLine();

        Cliente cliente = new Cliente(0, nome, documento);

        Console.WriteLine("\nData de saida (dd/MM/yyyy): ");
        DateTime saida = LerData();

        Console.WriteLine("Data de retorno (dd/MM/yyyy): ");
        DateTime retorno = LerData();

        Contrato contrato = empresa.registrarContrato(
            cliente, saida, retorno);

        if (contrato == null)
        {
            Console.WriteLine("Nao foi possivel registrar o contrato!");
            return;
        }

        Console.WriteLine("\nContrato numero: " + contrato.id);

        int continuar;

        do
        {
            Console.WriteLine("\n===== TIPOS CADASTRADOS =====");

            foreach (TipoEquipamento tipo in empresa.tipos)
            {
                Console.WriteLine(tipo.id + " - " +
                                  tipo.nome + " - R$ " +
                                  tipo.valorDiaria);
            }

            Console.Write("ID do tipo desejado: ");
            int idTipo = LerInt();

            Console.Write("Quantidade: ");
            int quantidade = LerInt();

            if (empresa.adicionarSolicitacao(
                contrato.id, idTipo, quantidade))
            {
                Console.WriteLine("Item adicionado ao contrato!");
            }
            else
            {
                Console.WriteLine("Nao foi possivel adicionar!");
            }

            Console.WriteLine("\nDeseja adicionar outro tipo?");
            Console.WriteLine("1 - Sim");
            Console.WriteLine("0 - Nao");

            continuar = LerInt();

        } while (continuar != 0);

        Console.WriteLine("\nContrato registrado!");
        Console.WriteLine("Numero: " + contrato.id);
    }

    // 6 - Liberar contrato

    static void LiberarContrato()
    {
        Console.Write("Numero do contrato: ");
        int id = LerInt();

        if (empresa.liberarContrato(id))
        {
            Console.WriteLine("Contrato liberado!");
        }
        else
        {
            Console.WriteLine(
                "Nao foi possivel liberar o contrato!");
            Console.WriteLine(
                "Verifique o contrato e a disponibilidade do estoque.");
        }
    }

    // 8 - Devolver equipamentos

    static void DevolverEquipamentos()
    {
        Console.Write("Numero do contrato: ");
        int id = LerInt();

        if (empresa.devolverContrato(id))
        {
            Console.WriteLine("\nDevolucao finalizada!");
        }
        else
        {
            Console.WriteLine(
                "Contrato nao encontrado ou ainda nao liberado!");
        }
    }
}
