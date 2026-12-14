using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace oaip24.Models
{
    public class UserService
    {
        private string filePath = "users.txt";

        public void SaveUsers(List<Account> accounts)
        {
            List<string> lines = new List<string>();
            foreach (Account acc in accounts)
            {
                string role = "Client";
                string name = "";
                if (acc is Employee)
                {
                    role = "Employee";
                }
                if (acc is User user)
                {
                    name = user.Name;
                }
                lines.Add(acc.Login + ";" + acc.Password + ";" + name + ";" + role);
            }
            File.WriteAllLines(filePath, lines);
        }

        public List<Account> LoadUsers()
        {
            List<Account> loaded = new List<Account>();
            if (!File.Exists(filePath))
            {
                return loaded;
            }

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                string[] parts = line.Split(';');
                if (parts.Length == 4)
                {
                    if (parts[3] == "Employee")
                    {
                        Employee e = new Employee();
                        e.Login = parts[0];
                        e.Password = parts[1];
                        e.Name = parts[2];
                        e.Department = new Department();
                        e.Department.Title = "Библиотека";
                        e.Position = "Библиотекарь";
                        loaded.Add(e);
                    }
                    else
                    {
                        Client c = new Client();
                        c.Login = parts[0];
                        c.Password = parts[1];
                        c.Name = parts[2];
                        loaded.Add(c);
                    }
                }
            }
            return loaded;
        }
    }
}