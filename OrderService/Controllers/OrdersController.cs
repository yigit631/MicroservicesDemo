
using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly HttpClient _httpClient;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
            _httpClient = new HttpClient();
        }

        // GET /api/orders
        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetAll()
        {
            return Ok(_orderService.GetAll());
        }

        // GET /api/orders/{id}
        [HttpGet("{id:int}")]
        public ActionResult<object> GetById(int id)
        {
            var order = _orderService.GetById(id);
            if (order == null)
                return NotFound();

            // Not: normalde ProductService adresini configten alırız.
            // Şimdilik sabit port 5001 varsayıyoruz.
            var productApiUrl = $"http://localhost:5001/api/products/{order.ProductId}";
            // hata durumlarını yakalama / circuit breaker yok şu an, temel seviye gösterim
            var productJson = _httpClient.GetStringAsync(productApiUrl).Result;

            // composite response
            return Ok(new {
                order.Id,
                order.ProductId,
                order.Quantity,
                product = System.Text.Json.JsonSerializer.Deserialize<object>(productJson)
            });
        }

        // POST /api/orders
        [HttpPost]
        public ActionResult<Order> Create(Order newOrder)
        {
            var created = _orderService.Create(newOrder);
            return CreatedAtAction(nameof(GetById),
                new { id = created.Id },
                created);
        }
    }
}
