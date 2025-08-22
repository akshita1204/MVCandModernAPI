using Microsoft.AspNetCore.Mvc;
using MVCandModernAPI.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace MVCandModernAPI.Controllers
{
    public class ProductController : Controller
    {
        private readonly HttpClient _httpClient;

        public ProductController()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7234/api/")
            };
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<Product> productList = new List<Product>();
            HttpResponseMessage response = await _httpClient.GetAsync("ProductApi/GetProducts");

            if (response.IsSuccessStatusCode)
            {
                string data = await response.Content.ReadAsStringAsync();
                productList = JsonConvert.DeserializeObject<List<Product>>(data);
            }

            return View(productList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                string data = JsonConvert.SerializeObject(product);
                StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
                HttpResponseMessage response = _httpClient.PostAsync("ProductApi/Post", content).Result;

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
            }
            return View(product);
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            Product product = null;

            // ✅ Correct URL for GET
            HttpResponseMessage response = _httpClient.GetAsync($"ProductApi/Get/{id}").Result;

            if (response.IsSuccessStatusCode)
            {
                string data = response.Content.ReadAsStringAsync().Result;
                product = JsonConvert.DeserializeObject<Product>(data);
            }

            if (product == null)
                return NotFound($"Product with ID {id} not found.");

            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (product == null)
                return BadRequest();

            // ✅ Correct URL for PUT
            string data = JsonConvert.SerializeObject(product);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");

            HttpResponseMessage response = _httpClient.PutAsync($"ProductApi/Put/{product.id}", content).Result;

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ModelState.AddModelError(string.Empty, "API update failed.");
            return View(product);
        }



        // Show confirmation page
        [HttpGet]
        public IActionResult Delete(int id)
        {
            HttpResponseMessage response = _httpClient.GetAsync($"ProductApi/Get/{id}").Result;

            if (!response.IsSuccessStatusCode)
                return NotFound($"Product with ID {id} not found.");

            string data = response.Content.ReadAsStringAsync().Result;
            var product = JsonConvert.DeserializeObject<Product>(data);

            if (product == null)
                return NotFound($"Product with ID {id} not found.");

            return View(product);
        }

        // Handle POST (form submission)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            HttpResponseMessage response = _httpClient.DeleteAsync($"ProductApi/Delete/{id}").Result;

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            return BadRequest("Failed to delete product.");
        }



    }
}