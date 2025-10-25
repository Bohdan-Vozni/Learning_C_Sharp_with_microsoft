using Shop.Data.Models;
using System.Collections.Generic;

namespace Shop.Data.interfaces
{
    public interface IAllUsers
    {
        IEnumerable<User> AllUser { get; }
    }
}
