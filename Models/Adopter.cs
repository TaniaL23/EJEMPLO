namespace AdopcionWeb.Models;

public class Adopter
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;

    // Navegación (1-N) a Adoptions
    public ICollection<Adoption> Adoptions { get; set; } = new List<Adoption>();
}
