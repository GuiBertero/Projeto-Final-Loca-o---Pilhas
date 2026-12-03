
using System.Collections.Generic;

public class TipoEquipamento
{
    public int id;
    public string nome;
    public decimal valorDiaria;
    public Queue<Equipamento> itens;

    public TipoEquipamento()
    {
        itens = new Queue<Equipamento>();
    }

    public void adicionarItem(Equipamento equipamento)
    {
        itens.Enqueue(equipamento);
    }

    public Equipamento retirarItem()
    {
        if (itens.Count == 0)
            return null;

        return itens.Dequeue();
    }
}
