using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace solved_activity_of_Lab_11
{
   public class Category
    {
       
            public int CategoryId { get; set; }
            public string CategoryName { get; set; }
            public ICollection<Book> Books { get; set; }
        }


    }

