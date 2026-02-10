using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapa_de_clases.Entities
{
    public class Student : CommunityMember
    {
        public string StudentId { get; set; }
        public string Major { get; set; }

        public override void ShowInfo()
        {
            Console.WriteLine($"Student: {FullName}, Major: {Major}");
        }
    }

}
