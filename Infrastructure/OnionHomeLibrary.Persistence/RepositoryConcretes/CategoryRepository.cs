using OnionHomeLibrary.Contract.RepositoryInterfaces;
using OnionHomeLibrary.Domain.Entities;
using OnionHomeLibrary.Persistence.ContextClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Persistence.RepositoryConcretes
{
    public class CategoryRepository(MyContext context) : BaseRepository<Category>(context), ICategoryRepository
    {
    }
}
