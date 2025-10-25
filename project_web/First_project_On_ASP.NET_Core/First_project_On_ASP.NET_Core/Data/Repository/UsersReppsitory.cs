using Shop.Data.interfaces;
using Shop.Data.Models;
using System.Collections.Generic;

namespace Shop.Data.Repository
{
    public class UsersReppsitory : IAllUsers
    {
        private readonly AppDBContent appDBContent;

        public UsersReppsitory (AppDBContent appDBContent)
        {
            this.appDBContent = appDBContent;
        }

        public IEnumerable<User> AllUser => appDBContent.User;

        
    }
}
