using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Application.DTOClasses
{
    public class ShelfDto : BaseDto
    {
        public string ShelfNo { get; set; }
        public int? RoomId { get; set; }
    }
}
