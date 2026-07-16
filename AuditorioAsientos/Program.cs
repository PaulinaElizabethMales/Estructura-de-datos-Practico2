using System;

namespace AuditorioAsientos
{
class Program
{
    static void Main(string[] args)
    {
        Auditorio auditorio = new Auditorio();
        
        Console.Write("Ingrese el nombre del Registrador 1: ");
        string nombre1 = Console.ReadLine() ?? "Registrador 1";

        Console.Write("Ingrese el nombre del Registrador 2: ");
        string nombre2 = Console.ReadLine() ?? "Registrador 2";


        Registrador r1 = new Registrador(nombre1);
        Registrador r2 = new Registrador(nombre2);

        // Simulación: 120 personas llegan
        for (int i = 1; i <= 120; i++)
        {
            Persona p = new Persona(i);

            // Alternar entre registradores
            if (i % 2 == 0)
                r1.Registrar(auditorio, p);
            else
                r2.Registrar(auditorio, p);
        }

        Console.WriteLine("\nAsignación de asientos:");
        auditorio.AsignarAsientos();

        // Aquí agregas la consulta interactiva
        bool continuar = true;
        while (continuar)
        {
            Console.Write("\n¿Desea consultar un asiento asignado? (s/n): ");
            string opcion = Console.ReadLine()?.ToLower() ?? "n";

            if (opcion == "s")
            {
                Console.Write("Ingrese el ID de la persona a consultar: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    auditorio.ConsultarPersona(id);
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Debe ingresar un número.");
                }
            }
            else
            {
                continuar = false;
                Console.WriteLine("Consulta finalizada.");
            }
        }

        Console.WriteLine("Proceso finalizado.");

    }
}


}
