using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Domain.Entities
{
    public class Shelf : BaseEntity
    {
        public string ShelfNo { get; set; }
        public int? RoomId { get; set; }

        //Relational Properties
        public virtual Room Room { get; set; }
        public virtual ICollection<Book> Books { get; set; }


    }
}
