using LVS.Data;
using LVS.Models;
using Microsoft.EntityFrameworkCore;


namespace LVS.Services
{
    public class ArticleMaintenance
    {
        private readonly WarehouseDbContext _context;


        public ArticleMaintenance(WarehouseDbContext context)
        {
            _context = context;                                 
        }       

        public async Task<Article> CreateAsync(Article article)
        {
            _context.Articles.Add(article);                             
            await _context.SaveChangesAsync();
            return article;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Article? article = await _context.Articles.FindAsync(id);
            if (article == null)
            {
                return false;
            }
            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<List<Article>> EditAsync(Article article)
        {
            Article? existingArticle   = await _context.Articles.FindAsync(article.Id);
            if (existingArticle == null)
            {
                return null;
            }
            existingArticle.ArticleNumber = article.ArticleNumber;
            existingArticle.ArticleName = article.ArticleName;
            existingArticle.Unit = article.Unit;
            existingArticle.TotalStock = article.TotalStock;
            existingArticle.MinimumStock = article.MinimumStock;
            existingArticle.MaximumStock = article.MaximumStock;
            existingArticle.Brand = article.Brand;
            existingArticle.EAN = article.EAN;
            
            await _context.SaveChangesAsync();
            return await _context.Articles.ToListAsync();
        }




    }
}
