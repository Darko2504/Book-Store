using Avenga.RentalStore.Services.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.Domain
{
    public class Cast : BaseEntity
    {
        public int MovieId { get; set; }
        public string Name { get; set; }
        public Part Part { get; set; }
    }
}
