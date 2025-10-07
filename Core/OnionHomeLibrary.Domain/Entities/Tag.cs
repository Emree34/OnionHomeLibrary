using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Domain.Entities
{
    public class Tag : BaseEntity
    {
        public string TagName { get; set; }

        //Relational Properties
        public virtual ICollection<BookTag> BookTags { get; set; }

    }
}
