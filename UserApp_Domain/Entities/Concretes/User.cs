using UserApp_Domain.Entities.Abstracts;

namespace UserApp_Domain.Entities.Concretes;

public class User:Entity
{
    public string? Name { get; set; }
    public string? Surname { get; set; }

}
