namespace SistemaEmpleados.Entidades;

public class TeamLeader : Empleado
{
    private int _cantidadPersonasACargo;

    public int CantidadPersonasACargo => _cantidadPersonasACargo;

    public TeamLeader(string nombre, decimal salarioBase, int cantidadPersonasACargo) : base(nombre, salarioBase)
    {
        _cantidadPersonasACargo = cantidadPersonasACargo;
    }

    public override decimal CalcularBono()
    {
        return SalarioBase * 0.15m;
    }

    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine($"Personas a cargo: {CantidadPersonasACargo}");
    }
}
