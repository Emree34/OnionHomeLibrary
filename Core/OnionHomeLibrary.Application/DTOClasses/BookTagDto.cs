using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Application.DTOClasses
{
    public class BookTagDto : BaseDto
    {
        public int BookId { get; set; }
        public int TagId { get; set; }

    }
}
