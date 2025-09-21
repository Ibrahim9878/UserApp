namespace UserApp_Domain.Entities.Abstracts;

public abstract class Entity
{

    public int Id { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; } = DateTime.Now;

}
