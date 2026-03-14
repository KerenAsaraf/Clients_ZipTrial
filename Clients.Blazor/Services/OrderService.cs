using Clients.Model;
using Microsoft.Extensions.Options;
using Products.Model;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Clients.Blazor.Services
{
    public class OrderService
    {
        private readonly HttpClient _httpClient;
        public OrderService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        const string URL = "https://localhost:7176/api/Order";


        public async Task<List<Order>> Read()
        {

            // כתובת השירות אליו פונים


            // קבלת תשובה משירות זה ושמירה שלה

            var response = await _httpClient.GetAsync(URL);
            response.EnsureSuccessStatusCode();

            // קריאה של התשובה כמחרוזת JSON, הוספת המרה מותאמת לרשימה של אובייקטים מסוג Country

            var jsonString = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy =

            JsonNamingPolicy.CamelCase,
            };

            return JsonSerializer.Deserialize<List<Order>>(jsonString, options);
        }


        public async Task SetCompleted(int id, bool isComplete)
        {
            var content = new StringContent(JsonSerializer.Serialize(isComplete),

            Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{URL}/SetCompleted/{id}/", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task<bool> Create(Order curOrder)
        {
            var content = new StringContent(JsonSerializer.Serialize(curOrder),
            Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(URL, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{response.StatusCode} - {errorContent}");
            }
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> Update(Order curOrder)
        {

            var content = new StringContent(JsonSerializer.Serialize(curOrder),

            Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{URL}/{curOrder.Id}", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{response.StatusCode} - {errorContent}");
            }
            return response.IsSuccessStatusCode;
        }

        //public async Task<bool> Update(Order curOrder, List<Product> curProducts)
        //{
        //    await Update(curOrder);
        //    List<OrderProduct> curOrderProducts = new List<OrderProduct>();
        //    foreach (Product curProduct in curProducts)
        //        curOrderProducts.Add(new OrderProduct(curOrder, curProduct, 1, 1));
        //    var content = new StringContent(JsonSerializer.Serialize(curOrderProducts),
        //    Encoding.UTF8, "application/json");
        //    var response = await _httpClient.PutAsync($"{URL}/OrderProducts", content);
        //    if (!response.IsSuccessStatusCode)
        //    {
        //        var errorContent = await response.Content.ReadAsStringAsync();
        //        // משאירים כאן נקודת עצירה, לזיהוי שגיאה בשמירה
        //        Console.WriteLine($"{response.StatusCode} - {errorContent}");
        //    }
        //    return response.IsSuccessStatusCode;
        //}

        public async Task<bool> Update(Order curOrder, List<Product> curProducts)
        {
            await Update(curOrder);
            List<OrderProduct> curOrderProducts = new List<OrderProduct>();
            foreach (Product curProduct in curProducts)
                curOrderProducts.Add(new OrderProduct(curOrder, curProduct, 1, 1));
            var content = new StringContent(JsonSerializer.Serialize(curOrderProducts),
            Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{URL}/OrderProducts", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{response.StatusCode} - {errorContent}");
            }
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> Delete(int id)
        {
            var response = await _httpClient.DeleteAsync($"{URL}/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"{response.StatusCode} - {errorContent}");
            }
            return response.IsSuccessStatusCode;
        }

        private async Task<Order> GetOrderWithMaxId()
        {
            var response = await _httpClient.GetAsync($"{URL}/GetOrderWithMaxId");
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();

                //משאירים כאן נקודת עצירה, לזיהוי שגיאה בשמירה

                Console.WriteLine($"{response.StatusCode} - {errorContent}");
            }
            var jsonString = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, };
            return JsonSerializer.Deserialize<Order>(jsonString, options); return JsonSerializer.Deserialize<Order>(jsonString, options);
        }

        public async Task<bool> Create(Order curOrder, List<Product> curProducts)
        {
            await Create(curOrder);
            Order maxIdOrder = await GetOrderWithMaxId();
            List<OrderProduct> curOrderProducts = new List<OrderProduct>();
            foreach (Product curProduct in curProducts)
                curOrderProducts.Add(new OrderProduct(maxIdOrder, curProduct, 1, 1));
            var content = new StringContent(JsonSerializer.Serialize(curOrderProducts),
            Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{URL}/OrderProducts", content);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();

                //משאירים כאן נקודת עצירה, לזיהוי שגיאות בשמירה.

                Console.WriteLine($"{response.StatusCode} - {errorContent}");
            }

            return response.IsSuccessStatusCode;
        }

        public async Task<List<OrderProduct>?> ReadOrderProducts(Order curOrder)
        {
            var response = await _httpClient.GetAsync($"{URL}/OrderProducts/{curOrder.Id}");
            response.EnsureSuccessStatusCode();


            var jsonString = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy =

            JsonNamingPolicy.CamelCase,
            };

            return JsonSerializer.Deserialize<List<OrderProduct>>(jsonString, options);
        }

        // פעולה 1: סינון רשימת הזמנות לפי חודש ספציפי
        public List<Order> FilterOrdersByMonth(List<Order> allOrders, int month)
        {
            return allOrders.Where(o => o.Date.Month == month).ToList();
        }

        public int Filter(List<Order> list, int month)
        {

            //מחזירה את אוסף ההזמנות מאותה שנה ראותו חרדש, אם השנה היא מינוס 1 אז מחזירה עבור כל השנים//
            int count = 0;

            foreach (Order item in list)
                if (item.Date.Month == month)
                    count++;

            return count;

        }

        public Dictionary<string, int> ToDictionary(List<Order> list)
        {
        //מחדירה משתנה מסרג מילוך הכולל עברר כל מספר חודש כמרת ההזמנות לארתו חרדש //
        Dictionary<string, int> dictionary = new Dictionary<string, int>();

            for (int i = 1; i <= 12; i++)
            {
                int count= Filter(list, i);
                dictionary.Add("Month" + i , count);

            }

            return dictionary;
        }

 }

            
        }
