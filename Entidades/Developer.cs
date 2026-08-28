namespace SistemaEmpleados.Entidades;

public class Developer: Empleado
{
    private string _lenguajePrincipal;

    public string LenguajePrincipal => _lenguajePrincipal;

    public Developer(string nombre, decimal salarioBase, string lenguajePrincipal) : base(nombre, salarioBase)
    {
        _lenguajePrincipal = lenguajePrincipal;
    }

    public override decimal CalcularBono()
    {
        return SalarioBase * 0.10m;
    }

    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine($"Lenguaje principal: {LenguajePrincipal}");
    }
}
