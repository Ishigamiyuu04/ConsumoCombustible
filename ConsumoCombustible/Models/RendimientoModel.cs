namespace ConsumoCombustible.Models;

public class RendimientoModel
{
    public decimal Kilometros { get; }
    public decimal Litros { get; }

    public RendimientoModel(decimal kilometros, decimal litros)
    {
        Kilometros = kilometros;
        Litros = litros;
    }

    public decimal CalcularRendimiento()
        => Kilometros / Litros;
}
