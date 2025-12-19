using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace GymManager.Models
{
    public class Payment
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int MemberId { get; set; }
        public int Amount { get; set; }
        public DateTime PayDate { get; set; }
    }
}
