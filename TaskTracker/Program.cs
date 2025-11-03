namespace TaskTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombre;
            bool mostrarAyuda = false;

            for (int i = 0; i < args.Length; i++)
            {
                string argActual = args[i];
                switch (argActual) 
                {
                    case "add":
                        if (i + 1 < args.Length)
                        {
                            nombre = args[i + 1];
                            Console.WriteLine($"El nombre de la tarea es: {nombre}");
                            i++;
                        }
                        else
                        {
                            Console.WriteLine("Error: La opción add requiere un valor.");
                            return;
                        }
                        break;
                    case "help":
                        mostrarAyuda = true;
                        break;
                }
            }
            if (mostrarAyuda)
            {
                MostrarAyuda();
            }
        }

        public static void MostrarAyuda()
        {
            Console.WriteLine("Gestion de tareas:");
            Console.WriteLine("  Ejecuta la aplicación con opciones.");
            Console.WriteLine("");
            Console.WriteLine("Opciones:");
            Console.WriteLine("  add <valor>   Define la tarea a guardar.");
            Console.WriteLine("  help          Muestra este mensaje de ayuda.");
        }
    }
}
