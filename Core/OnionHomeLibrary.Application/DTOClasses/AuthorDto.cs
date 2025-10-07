using OnionHomeLibrary.Application.ManagerInterfaces;
using OnionHomeLibrary.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Application.DTOClasses
{
    public class AuthorDto : BaseDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
       
    }
}
