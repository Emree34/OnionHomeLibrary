using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.ValidatorStructure.ViewModels.Rooms.RequsetModels
{
    public class UpdateRoomRequestModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "{0} zorunlu bir alandır")]
        [Display(Name = "Oda Ismi")]
        [StringLength(14, MinimumLength = 5, ErrorMessage = "{0} en fazla {1} karakter olabilir. en az {2} karakter olabilir ")]
        public string RoomTitle { get; set; }
    }
}
