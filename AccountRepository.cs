using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oaip24.Models
{
    public static class AccountRepository
    {
        public static List<Account> Accounts = new List<Account>();
        private static UserService userService = new UserService();

        public static void SaveToFile()
        {
            userService.SaveUsers(Accounts);
        }

        public static void LoadFromFile()
        {
            Accounts = userService.LoadUsers();
        }
    }
}

