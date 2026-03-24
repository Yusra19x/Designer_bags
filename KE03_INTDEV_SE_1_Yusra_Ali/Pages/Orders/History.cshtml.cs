using Microsoft.AspNetCore.Mvc.RazorPages;
using DataAccessLayer.Interfaces;
using DataAccessLayer.Models;

namespace KE03_INTDEV_SE_1_Yusra_Ali.Pages.Orders
{
    public class HistoryModel : PageModel
    {
        private readonly IOrderRepository _orderRepository;

        public List<OrderGroupViewModel> GroupedOrders { get; set; } = new();

        public HistoryModel(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public void OnGet()
        {
            var orders = _orderRepository.GetAllOrders()
                .OrderByDescending(o => o.Date)
                .ToList();

            GroupedOrders = orders
                .GroupBy(o => o.Date)
                .Select((group, index) => new OrderGroupViewModel
                {
                    GroupNumber = index + 1,
                    Date = group.Key,
                    Items = group.ToList(),
                    TotalAmount = group.Sum(x => x.Price)
                })
                .ToList();
        }

        public class OrderGroupViewModel
        {
            public int GroupNumber { get; set; }
            public DateTime Date { get; set; }
            public List<Order> Items { get; set; } = new();
            public decimal TotalAmount { get; set; }
        }
    }
}