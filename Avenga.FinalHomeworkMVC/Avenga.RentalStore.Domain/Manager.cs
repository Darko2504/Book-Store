using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.Domain
{
    public class Manager : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ManagerPassword { get; set; }

    }
}
