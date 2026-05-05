using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class ProductService
    {
        ProductRepo repo;
        Mapper mapper;
        public ProductService(ProductRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper(); 
        }

        public List<ProductDTO> Get()
        {
            var data = repo.Get();
            return mapper.Map<List<ProductDTO>>(data);
        }
        public ProductDTO Get(int id)
        {
            var data = repo.Get(id);
            return mapper.Map<ProductDTO>(data);
        }
        public bool Create(ProductDTO product) { 
            var mapped = mapper.Map<Product>(product);
            return repo.Create(mapped);    
        }
        public bool Update(ProductDTO product)
        {
            var mapped = mapper.Map<Product>(product);
            return repo.Update(mapped);
        }
        public bool Delete(int id)
        {
            
            return repo.Delete(id);
        }
    }
}
