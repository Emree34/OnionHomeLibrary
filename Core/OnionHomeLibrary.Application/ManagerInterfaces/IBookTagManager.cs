using OnionHomeLibrary.Application.DTOClasses;
using OnionHomeLibrary.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Application.ManagerInterfaces
{
    public interface IBookTagManager : IManager<BookTagDto,BookTag>
    {
    }
}
