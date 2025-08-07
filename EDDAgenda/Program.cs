using System;

class Program
{
    static void Main()
    {
        ListaEnlazadaAgenda agenda = new ListaEnlazadaAgenda();
        int opcion;

        do
        {
            Console.WriteLine("\n===== AGENDA DE CONTACTOS =====");
            Console.WriteLine("1. Agregar contacto");
            Console.WriteLine("2. Eliminar contacto");
            Console.WriteLine("3. Mostrar todos los contactos");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
            
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("❌ Opción inválida, ingrese un número.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese el nombre: ");
                    string nombre = Console.ReadLine();
                    Console.Write("Ingrese el teléfono: ");
                    string telefono = Console.ReadLine();
                    Console.Write("Ingrese el correo: ");
                    string correo = Console.ReadLine();
                    agenda.AgregarContacto(new Contacto(nombre, telefono, correo));
                    break;

                case 2:
                    Console.Write("Ingrese el nombre del contacto a eliminar: ");
                    string nombreEliminar = Console.ReadLine();
                    agenda.EliminarContacto(nombreEliminar);
                    break;

                case 3:
                    agenda.MostrarContactos();
                    break;

                case 4:
                    Console.WriteLine("👋 Saliendo de la agenda...");
                    break;

                default:
                    Console.WriteLine("❌ Opción no válida.");
                    break;
            }
        }
        while (opcion != 4);
    }
}
