using System;
using System.Collections.Generic;

namespace AuditorioAsientos
{
    class Auditorio
    {
        private Queue<Persona> cola = new Queue<Persona>();
        private int capacidad = 100;
        private int asientoActual = 1;

        public void RegistrarLlegada(Persona p)
        {
            if (cola.Count < capacidad)
                cola.Enqueue(p);
            else
                Console.WriteLine($"No hay asientos disponibles para Persona {p.Id}");
        }

        public void AsignarAsientos()
        {
            int ocupados = 0;

            Console.WriteLine("\n--------------------------------------");
            Console.WriteLine("| Persona ID | Asiento asignado       |");
            Console.WriteLine("--------------------------------------");

            while (cola.Count > 0 && asientoActual <= capacidad)
            {
                Persona p = cola.Dequeue();
                Console.WriteLine($"| {p.Id,-10} | {asientoActual,-20} |");
                asientoActual++;
                ocupados++;
            }

            Console.WriteLine("--------------------------------------");

            int libres = capacidad - ocupados;
            Console.WriteLine($"\nResumen del proceso:");
            Console.WriteLine($"Asientos ocupados: {ocupados}");
            Console.WriteLine($"Asientos libres: {libres}");
        }

        // Metodo de consulta
        public void ConsultarPersona(int id)
        {
            if (id <= capacidad)
                Console.WriteLine($"La Persona {id} obtuvo asiento {id}");
            else
                Console.WriteLine($"La Persona {id} no obtuvo asiento.");
        }


    }
}
