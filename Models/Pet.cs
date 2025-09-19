namespace AdopcionWeb.Models;

public class Pet
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Age { get; set; }              // en años
    public string Type { get; set; } = null!; // perro, gato, etc.
    public string AdoptionStatus { get; set; } = "disponible"; // disponible/adoptada

    // Navegación (1-0..1) hacia Adoption
    public Adoption? Adoption { get; set; }
}
