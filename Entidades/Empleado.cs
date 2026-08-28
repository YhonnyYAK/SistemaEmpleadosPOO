namespace SistemaEmpleados.Entidades;

public class Empleado
{
    // Campos privados
    private string _nombre;
    private decimal _salarioBase;

    // Propiedades públicas de solo lectura.
    public string Nombre => _nombre;
    public decimal SalarioBase => _salarioBase;

    public Empleado(string nombre, decimal salarioBase)
    {
        _nombre = nombre;
        _salarioBase = salarioBase;
    }

    public virtual decimal CalcularBono()
    {
        return SalarioBase * 0.05m;
    }

    public virtual void MostrarInformacion()
    {
        Console.WriteLine($"Tipo de empleado: {GetType().Name}");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Salario base: {SalarioBase:N2}");
        Console.WriteLine($"Bono: {CalcularBono():N2}");
        Console.WriteLine($"Salario total: {SalarioBase + CalcularBono():N2}");
    }
}
