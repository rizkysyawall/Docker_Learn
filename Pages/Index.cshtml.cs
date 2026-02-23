using Dapper;
using Lab_Dockerv2.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Lab_Dockerv2.Pages
{
    public class IndexModel : PageModel
    {
        public List<ProductModel> Products = new();
        private readonly ILogger<IndexModel> _logger;
        private readonly IConfiguration _configuration;

        public IndexModel(ILogger<IndexModel> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var connString = _configuration.GetConnectionString("DefaultConnection");
            var query = "SELECT * FROM [Product]";
            using (IDbConnection db = new SqlConnection(connString))
            {
                var result = await db.QueryAsync<ProductModel>(query);
                Products = result.ToList();
            }
            return Page();
        }
    }
}
