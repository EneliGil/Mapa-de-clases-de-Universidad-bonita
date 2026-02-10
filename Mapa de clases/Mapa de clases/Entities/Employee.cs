using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapa_de_clases.Entities
{
    public class Employee : CommunityMember
    {
        public decimal Salary { get; set; }

        public override void ShowInfo()
        {
            Console.WriteLine($"Employee: {FullName}, Salary: {Salary}");
        }
    }

}
