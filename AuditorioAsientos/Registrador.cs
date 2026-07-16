namespace AuditorioAsientos
{
    class Registrador
    {
        public string Nombre { get; set; }

        public Registrador(string nombre)
        {
            Nombre = nombre;
        }

        public void Registrar(Auditorio auditorio, Persona p)
        {
            auditorio.RegistrarLlegada(p);
            Console.WriteLine($"{Nombre} registró a Persona {p.Id}");
        }
    }
}
