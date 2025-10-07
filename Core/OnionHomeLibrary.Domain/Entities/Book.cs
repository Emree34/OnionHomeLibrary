using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Domain.Entities
{
    public class Book : BaseEntity
    {
        public string Name { get; set; }
        public int? ShelfId { get; set; }
        public int? CategoryId { get; set; }
        public int? AuthorId { get; set; }



        //Relational Properties
        public virtual Shelf Shelf { get; set; }
        public virtual Category Category { get; set; }
        public virtual Author Author { get; set; }
        public virtual ICollection<BookTag> BookTags { get; set; }


    }
}
