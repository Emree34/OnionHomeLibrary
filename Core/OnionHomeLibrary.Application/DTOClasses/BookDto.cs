using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Application.DTOClasses
{
    public class BookDto : BaseDto
    {
        public string Name { get; set; }
        public int? ShelfId { get; set; }
        public int? CategoryId { get; set; }
        public int? AuthorId { get; set; }
    }
}
