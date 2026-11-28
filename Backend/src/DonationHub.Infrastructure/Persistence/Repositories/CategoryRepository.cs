using DonationHub.Application.Common.Interfaces;
using DonationHub.Domain.Entities.Categories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Persistence.Repositories
{
    public sealed class CategoryRepository(AppDbContext dbContext)
    : GenericRepository<Category>(dbContext), ICategoryRepository
    {
        public async Task<(string NameAr, string NameEn)?> GetCategoryNamesAsync(Guid categoryId, CancellationToken ct = default)
        {
            var category= await _dbContext.Categories
                    .AsNoTracking()
                    .Where(c => c.Id == categoryId)
                    .Select(c => new
                    {
                        c.NameAr,
                        c.NameEn
                    })
                    .FirstOrDefaultAsync(ct);

            return category is null
                        ? null
                        : (category.NameAr, category.NameEn);
        }
    }
}
