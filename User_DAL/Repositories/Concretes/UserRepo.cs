using User_DAL.Context;
using User_DAL.Repositories.Abstracts;
using UserApp_Domain.Entities.Concretes;

namespace User_DAL.Repositories.Concretes;

public class UserRepo: GenericRepo<User>, IUserRepo
{
    public UserRepo(UserAppDbContext context) : base(context)
    {

    }
}
