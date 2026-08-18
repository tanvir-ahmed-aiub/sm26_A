using AutoMapper;
using BLL.Models;
using DAL.EF.Tables;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class OrderService
    {
        OrderRepo repo;
        OrderDetailRepo repo2;
        IMapper mapper;
        public OrderService(OrderRepo repo, IMapper mapper,OrderDetailRepo repo2)
        {
            this.repo = repo;
            this.mapper = mapper;
            this.repo2 = repo2;
        }

        public bool PlaceOrder(OrderPlaceModel orderPlace) {

            double amount = 0;
            foreach (var item in orderPlace.Products) {
                amount += item.Qty * item.Price;
            }

            var order = new Order() { 
                CusId = orderPlace.CusId,
                Status ="Ordered",
                Date = DateOnly.FromDateTime(DateTime.Now),
                Amount = (decimal)amount
            };
            var od = repo.Create(order);

            foreach (var item in orderPlace.Products) {
                var oitems = new OrderDetail()
                {
                    Oid = od.Id,
                    Pid = item.Id,
                    Qty = item.Qty,
                    Price = (decimal)item.Price,
                };
                repo2.Create(oitems);

            }

            return true;
        }
    }
}
