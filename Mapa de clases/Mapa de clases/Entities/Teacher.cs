using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapa_de_clases.Entities
{
    public class Teacher : Employee
    {
        public string Department { get; set; }

        public override void ShowInfo()
        {
            Console.WriteLine($"Teacher: {FullName}, Department: {Department}");
        }
    }

}
