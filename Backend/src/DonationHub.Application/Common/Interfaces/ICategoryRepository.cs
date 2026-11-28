using DonationHub.Domain.Entities.Categories;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<(string NameAr, string NameEn)?> GetCategoryNamesAsync(
            Guid categoryId,
            CancellationToken ct = default);

    }
}
