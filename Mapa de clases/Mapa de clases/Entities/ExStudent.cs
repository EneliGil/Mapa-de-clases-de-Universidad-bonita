using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapa_de_clases.Entities
{
    public class ExStudent : Student
    {
        public int GraduationYear { get; set; }

        public override void ShowInfo()
        {
            Console.WriteLine($"Ex-Student: {FullName}, Graduated: {GraduationYear}");
        }
    }

}
