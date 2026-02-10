using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapa_de_clases.Entities
{
    public class University
    {
        public string Name { get; set; }
        public List<CommunityMember> Members { get; set; }

        public University(string name)
        {
            Name = name;
            Members = new List<CommunityMember>();
        }

        public void AddMember(CommunityMember member)
        {
            Members.Add(member);
        }

        public void ShowMembers()
        {
            Console.WriteLine($"University: {Name}");
            foreach (var member in Members)
            {
                member.ShowInfo();
            }
        }
    }
}