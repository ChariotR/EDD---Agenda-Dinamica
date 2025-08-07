using System;

public class ListaEnlazadaAgenda
{
    private Nodo cabeza;

    public ListaEnlazadaAgenda()
    {
        cabeza = null;
    }

    public void AgregarContacto(Contacto nuevo)
    {
        Nodo nuevoNodo = new Nodo(nuevo);
        if (cabeza == null)
        {
            cabeza = nuevoNodo;
        }
        else
        {
            Nodo actual = cabeza;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevoNodo;
        }
        Console.WriteLine("✅ Contacto agregado correctamente.");
    }

    public void EliminarContacto(string nombre)
    {
        if (cabeza == null)
        {
            Console.WriteLine("❌ La agenda está vacía.");
            return;
        }

        if (cabeza.Dato.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
        {
            cabeza = cabeza.Siguiente;
            Console.WriteLine($"✅ Contacto '{nombre}' eliminado.");
            return;
        }

        Nodo actual = cabeza;
        Nodo anterior = null;

        while (actual != null && !actual.Dato.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
        {
            anterior = actual;
            actual = actual.Siguiente;
        }

        if (actual == null)
        {
            Console.WriteLine($"❌ Contacto '{nombre}' no encontrado.");
        }
        else
        {
            anterior.Siguiente = actual.Siguiente;
            Console.WriteLine($"✅ Contacto '{nombre}' eliminado.");
        }
    }

    public void MostrarContactos()
    {
        if (cabeza == null)
        {
            Console.WriteLine("📭 La agenda está vacía.");
            return;
        }

        Nodo actual = cabeza;
        Console.WriteLine("\n📋 Lista de contactos:");
        while (actual != null)
        {
            Console.WriteLine(actual.Dato.ToString());
            actual = actual.Siguiente;
        }
    }
}
