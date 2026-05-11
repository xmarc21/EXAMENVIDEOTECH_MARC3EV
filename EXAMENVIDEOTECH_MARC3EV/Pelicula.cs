public class Pelicula
{
    // Atributos privados
    private string titulo;
    private string director;
    private int anyo;
    private bool disponible;

    // Constructor
    public Pelicula(string titulo, string director, int anyo, bool disponible)
    {
        this.titulo = titulo;
        this.director = director;
        this.anyo = anyo;
        this.disponible = disponible;
    }

    // Propiedades públicas
    public string Titulo
    {
        get { return titulo; }
    }

    public string Director
    {
        get { return director; }
    }

    public int Anyo
    {
        get { return anyo; }
    }

    public bool Disponible
    {
        get { return disponible; }
    }

    // Método ToString
    public override string ToString()
    {
        return titulo + " - " + director + " (" + anyo + ")";
    }
}