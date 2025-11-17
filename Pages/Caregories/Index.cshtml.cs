using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Pal_Adel_Lab2.Data;
using Pal_Adel_Lab2.Models;

namespace Pal_Adel_Lab2.Pages.Caregories
{
    public class IndexModel : PageModel
    {
        private readonly Pal_Adel_Lab2.Data.Pal_Adel_Lab2Context _context;

        public IndexModel(Pal_Adel_Lab2.Data.Pal_Adel_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Category = await _context.Category.ToListAsync();
        }
    }
}
