
public class Equipamento
{
    public int patrimonio;
    public bool avariado;
    public TipoEquipamento tipo;

    public Equipamento()
    {
        avariado = false;
    }

    public Equipamento(int patrimonio, TipoEquipamento tipo)
    {
        this.patrimonio = patrimonio;
        this.tipo = tipo;
        avariado = false;
    }
}
