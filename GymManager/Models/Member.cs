using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using System;

namespace GymManager.Models
{
    public class Member
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Gender { get; set; }

        public DateTime DOB { get; set; }

        public decimal Amount { get; set; }

        public string Timing { get; set; }
        


    }
}
