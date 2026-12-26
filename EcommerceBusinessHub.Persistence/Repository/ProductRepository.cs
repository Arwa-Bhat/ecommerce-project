using EcommerceBusinessHub.Application.Abstraction.IRepository;
using EcommerceBusinessHub.Application.RRModels.Product;
using EcommerceBusinessHub.Application.Utils.Result;
using EcommerceBusinessHub.Domain.Entities;
using EcommerceBusinessHub.Persistence.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Persistence.Repository
{
    public class ProductRepository(EcommerceBusinessHubContext context) : BaseRepository<Product>(context), IProductRepository
    {

        public async Task<IEnumerable<ProductResponseWithDetails>> GetProductsByCategoryId(Guid categoryId)
        {



            var products = await context.Database.SqlQuery<ProductResponseWithDetails>($@"SELECT P.Id, SubCategoryId, PD.Id AS ProductDetailId, Title, Brand, P.[Description], Units,PurchasePrice, SellPrice, Discount, Quantity,Size,PD.FileName, PD.FilePath 
                                                            FROM Products P
                                                            INNER JOIN ProductDetails PD
                                                            ON P.Id = PD.ProductId
                                                            where P.SubCategoryId ={categoryId}").ToListAsync();


            return products;
        }

        public async Task<IEnumerable<ProductResponseWithJsonResult>> GetProductsByCatId(Guid categoryId)
        {

            var products = await context.Database.SqlQuery<ProductResponseWithJsonResult>($@"SELECT P.Id, P.Title, P.Brand, P.[Description], P.Units,
                                                                           P.SubCategoryId, P.CreatedOn,
	                                                                       (
		                                                                        SELECT PD.Id , PurchasePrice,SellPrice, Discount,Quantity,Size, FilePath, [FileName] ,PD.ProductId,CreatedOn
                                                                                FROM ProductDetails PD
		                                                                        WHERE PD.ProductId = P.Id
		                                                                        FOR JSON PATH --, WITHOUT_ARRAY_WRAPPER
	                                                                        ) AS ProductDetailsJson

                                                                            FROM Products P
                                                                            WHERE P.SubCategoryId =  {categoryId}").ToListAsync();





    //                                        (
    ////                                            SELECT  PD.Id AS ProductDetailsId,  PurchasePrice,SellPrice, Discount,Quantity,Size,FilePath,[FileName],PD.ProductId,CreatedOn

    ////                                            FROM ProductDetails  PD
    ////                                            WHERE PD.ProductId = P.Id
    ////                                            FOR JSON PATH --, WITHOUT_ARRAY_WRAPPER
    ////                                        ) AS ProductDetailsJson
    ////                                    FROM Products P
    ////                                    WHERE P.SubCategoryId = {categoryId}
            return products;
        }

        //public async Task<int> InsertProductWithDetails(ProductWithDetails model)
        //{
        //    string query = $@"INSERT INTO Products VALUES('{model.ProductId}', '{model.ProductRequest.Title}', '{model.ProductRequest.Brand}','{model.ProductRequest.Description}', {(int)model.ProductRequest.Units} , '{model.ProductRequest.CategoryId}', '{model.CreatedOn}')";

        //    query += $@" INSERT INTO ProductDetails VALUES('{Guid.CreateVersion7()}', {model.ProductRequest.Price}, {model.ProductRequest.Discount}, '{model.FilePath}', '{model.FileName}', '{model.ProductId}', '{DateTimeOffset.UtcNow}')";



        //    return await context.Database.ExecuteSqlAsync($@"{query}");
        //}
    }
    //public class ProductRepository(EcommerceBusinessHubContext context):BaseRepository<Product>(context),IProductRepository
    //{
    //public async Task<IEnumerable<ProductResponseWithJsonResult>> GetProductsByCatId(Guid id)
    //{
    //      #region Get Product With Json Response By Id
    //public async Task<IEnumerable<ProductJsonResponse>> GetProductsJsonByCatId(Guid categoryId)
    //{
    //    return await context.Database.SqlQuery<ProductJsonResponse>($@"SELECT P.Id,  P.Title, P.Brand,  P.[Description],P.Units,P.SubCategoryId,P.CreatedOn,
    //                                        (
    ////                                            SELECT  PD.Id AS ProductDetailsId,  PurchasePrice,SellPrice, Discount,Quantity,Size,FilePath,[FileName],PD.ProductId,CreatedOn

    ////                                            FROM ProductDetails  PD
    ////                                            WHERE PD.ProductId = P.Id
    ////                                            FOR JSON PATH --, WITHOUT_ARRAY_WRAPPER
    ////                                        ) AS ProductDetailsJson
    ////                                    FROM Products P
    ////                                    WHERE P.SubCategoryId = {categoryId}").ToListAsync();
    //}
    //#endregion
    //var products = await context.Database.SqlQuery<ProductResponseWithJsonResult>($@"  SELECT P.Id, P.Title, P.Brand, P.[Description], P.Units, P.SubCategoryId, P.CreatedOn,
    //                                                                (
    //                                                                  SELECT PD.Id , PurchasePrice,SellPrice,Discount,Quantity,Size, FilePath, [FileName],PD.ProductId
    //                                                                  FROM ProductDetails PD
    //                                                                  WHERE PD.ProductId = P.Id
    //                                                                  FOR JSON PATH --, WITHOUT_ARRAY_WRAPPER
    //                                                                 ) AS ProductDetailsJson

    //                                                                    FROM Products P
    //                                                                    WHERE P.SubCategoryId ={id}").ToListAsync();

    //    return products;
    //}

    //public async Task<IEnumerable<ProductResponse>> GetProductsBySubCatId(Guid subCatId)
    //{
    //    var products = await context.Database.SqlQuery<ProductResponse>($@"select P.Id,Title,Brand,P.[Description],Units,SubCategoryId,P.CreatedOn,PurchasePrice,SellPrice,Discount,Quantity,Size,
    //   Pd.FilePath , Pd.FileName,ProductId from Products P inner join ProductDetails Pd on P.Id=Pd.ProductId where P.SubCategoryId={subCatId}").ToListAsync();
    //    return products;
    //}

    //public Task<IEnumerable<ProductResponse>> GetProductsByCategoryId(Guid categoryId)
    //{
    //    throw new NotImplementedException();
    //}


    //mainnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnnn.1000
    //public async Task<IEnumerable<ProductResponse>> GetProductsByCategoryId(Guid categoryId)
    //{
    //    //  context.Database.fro
    //    //context.Database.ExecuteSqlRaw("SELECT * FROM Products WHERE CategoryId = {0}", id); 


    //    var products = await context.Database.SqlQuery<ProductResponse>($@"SELECT P.Id, SubCategoryId, PD.Id AS ProductDetailId, Title, Brand, P.[Description],P.CreatedOn,PurchasePrice, Units, SellPrice, Discount,Quantity,Size, PD.FileName, PD.FilePath 
    //                                                  ,ProductId  FROM Products P
    //                                                    INNER JOIN ProductDetails PD
    //                                                    ON P.Id = PD.ProductId
    //                                                    where P.SubCategoryId = {categoryId}").ToListAsync();


    //    return products;
    //}
    //public async Task<IEnumerable<ProductResponse>> GetProductsByCategoryId(Guid categoryId)
    //{
    //    //  context.Database.fro
    //    //context.Database.ExecuteSqlRaw("SELECT * FROM Products WHERE CategoryId = {0}", id); 


    //    var products = await context.Database.SqlQuery<ProductResponse>($@"SELECT P.Id, CategoryId, PD.Id AS ProductDetailId, Title, Brand, [Description], Units, Price, Discount, PD.FileName, PD.FilePath 
    //                                                    FROM Products P
    //                                                    INNER JOIN ProductDetails PD
    //                                                    ON P.Id = PD.ProductId
    //                                                    where P.CategoryId = {categoryId}").ToListAsync();


    //    return products;
    //}
    //}
}
