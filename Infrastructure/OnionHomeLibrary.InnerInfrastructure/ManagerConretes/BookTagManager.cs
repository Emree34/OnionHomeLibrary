using AutoMapper;
using OnionHomeLibrary.Application.DTOClasses;
using OnionHomeLibrary.Application.ManagerInterfaces;
using OnionHomeLibrary.Contract.RepositoryInterfaces;
using OnionHomeLibrary.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.InnerInfrastructure.ManagerConretes
{
    public class BookTagManager(IBookTagRepository repository,IMapper mapper) : BaseManager<BookTagDto,BookTag>(repository,mapper), IBookTagManager
    {
    }
}
