namespace AdopcionWeb.Models;

public class Adoption
{
    public int Id { get; set; }

    // FK a Pet (UNIQUE para que cada mascota tenga como mucho 1 adopción)
    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;

    // FK a Adopter
    public int AdopterId { get; set; }
    public Adopter Adopter { get; set; } = null!;

    public DateTime AdoptedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "completada"; // opcional: en_proceso/completada
}
