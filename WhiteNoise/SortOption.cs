using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhiteNoise.Model;

namespace WhiteNoise
{
    public class SortOption
    {
        public string DisplayName { get; set; }
        public Func<IQueryable<Product>, IOrderedQueryable<Product>> OrderBy { get; set; }
    }
}
