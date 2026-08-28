namespace SistemaEmpleados.Entidades;

public class Manager : Empleado
{
    private string _departamento;

    public string Departamento => _departamento;

    public Manager(string nombre, decimal salarioBase, string departamento) : base(nombre, salarioBase)
    {
        if (string.IsNullOrWhiteSpace(departamento))
        {
            throw new ArgumentException("El departamento no puede estar vacío.");
        }

        _departamento = departamento;
    }

    public override decimal CalcularBono()
    {
        return SalarioBase * 0.20m;
    }

    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        Console.WriteLine($"Departamento: {Departamento}");
    }
}