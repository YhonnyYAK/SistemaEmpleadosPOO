using System.Drawing;
using SistemaEmpleados.Entidades;

Console.ForegroundColor = ConsoleColor.Green;   
Console.WriteLine();
Console.WriteLine(new String('=',45));
Console.WriteLine("NTTDATA [CHAPTER .NET]");
Console.WriteLine(new String('=',45));
Console.WriteLine("Yoni Abad");
Console.WriteLine();

List<Empleado> empleados = new List<Empleado>
{
    new Developer("Frank C.", 4000m, "C#"),
    new TeamLeader("Rony C", 4200m, 6),
    new Manager("Lysset G", 5000m, "Tecnología")
};

foreach (Empleado empleado in empleados)
{
    Console.WriteLine(new string('-', 45));
    empleado.MostrarInformacion();
}

Console.WriteLine(new string('-', 45));
Console.ReadLine();
