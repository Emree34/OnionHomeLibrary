using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Domain.Entities
{
    public class Room : BaseEntity
    {
        public string RoomTitle { get; set; }

        //Relational Properties
        public virtual ICollection<Shelf> Shelves { get; set; }
    }
}
