using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Application.RRModels.ProductDetails;
using EcommerceBusinessHub.Domain.Entities;
using EcommerceBusinessHub.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Persistence.Repository
{
    public class ProductDetailsRepository(EcommerceBusinessHubContext context) : BaseRepository<ProductDetails>(context), IProductDetailsRepository
    {
        public async Task<ProductDetailsWithFilesResponse> GetProductDetailsWithFilesById(Guid pId, Guid productDetailsId)
        {
            var product = await context.Database.SqlQuery<ProductDetailsWithFilesResponse>($@"SELECT P.Id,  P.Title, P.Brand,  P.[Description],P.Units,P.CategoryId,P.CreatedOn,
                                         (
                                              SELECT  Price, Discount
                                              FROM ProductDetails  PD
                                              WHERE PD.Id = {productDetailsId}
                                              FOR JSON PATH
                                          ) AS ProductDetailsJson,
                                           (
                                              SELECT F.FilePath,F.[FileName]
                                              FROM ProductDetails  PD
                                               RIGHT JOIN AppFiles F 
                                             ON PD.Id = F.EntityId
                                             WHERE PD.Id = {productDetailsId}
                                              FOR JSON PATH
                                          ) AS AppFilesJson
                                      FROM Products P
                                      WHERE P.Id = {pId}").FirstOrDefaultAsync();
            return product;
        }

        public async Task<ProductDetailsWithFilesResponse> GetProductFullDetailsById(Guid id)
        {
            var product = await context.Database.SqlQuery<ProductDetailsWithFilesResponse>($@"SELECT P.Id,  P.Title, P.Brand,  P.[Description],P.Units,P.CategoryId, PD.Price, PD.Discount,
                                                                                                PD.FilePath, PD.FileName,PD.Id AS ProductDetailId, PD.CreatedOn,
                                                                                                (
                                                                                                        SELECT F.FilePath,F.[FileName]
                                                                                                        FROM ProductDetails  PD
                                                                                                        RIGHT JOIN AppFiles F 
                                                                                                        ON PD.Id = F.EntityId
                                                                                                        WHERE PD.Id = {id}
                                                                                                        FOR JSON PATH
                                                                                                    ) AS AppFilesJson
                                                                                                FROM Products P
                                                                                                 INNER JOIN  ProductDetails  PD
                                                                                                ON P.Id = PD.productId
                                                                                                WHERE PD.Id = {id}
                                                                                                   ").FirstOrDefaultAsync();
            return product;
        }
    }
}
