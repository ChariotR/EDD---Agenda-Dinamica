public class Nodo
{
    public Contacto Dato { get; set; }
    public Nodo Siguiente { get; set; }

    public Nodo(Contacto contacto)
    {
        Dato = contacto;
        Siguiente = null;
    }
}
