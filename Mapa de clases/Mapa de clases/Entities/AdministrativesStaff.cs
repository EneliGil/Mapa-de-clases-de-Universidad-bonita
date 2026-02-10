using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapa_de_clases.Entities
{
    public class AdministrativeStaff : Employee
    {
        public string Office { get; set; }

        public override void ShowInfo()
        {
            Console.WriteLine($"Administrative Staff: {FullName}, Office: {Office}");
        }
    }

}
