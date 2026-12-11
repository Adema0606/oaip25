using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oaip24.Models
{
    public class Employee : User 
    {
         public Department Department { get; set; }
         public string Position { get; set; }

    }
}
