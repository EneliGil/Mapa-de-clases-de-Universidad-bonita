using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapa_de_clases.Entities
{
    public class CommunityMember
    {
        public string FullName { get; set; }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Community Member: {FullName}");
        }
    }

}
