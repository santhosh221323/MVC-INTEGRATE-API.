using EmployeeAPITASKMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPITASKMVC.Controllers
{
    public class EmployeeController : Controller
    {

        private readonly HttpClient _client;
        private readonly string BaseUrl = "https://localhost:7021/api/Employee/";

        public EmployeeController(HttpClient httpClient)
        {
            _client = httpClient;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _client.GetFromJsonAsync<List<Employee>>(BaseUrl + "GetAll");
            return View(students ?? new List<Employee>());
        }
        public IActionResult Create()
        {
            return View();
        }

        // CREATE - POST
        [HttpPost]
        public async Task<IActionResult> Create(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                return View(emp);
            }

            var response = await _client.PostAsJsonAsync(BaseUrl + "Create", emp);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View(emp);
        }


        // EDIT - GET
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _client.GetFromJsonAsync<Employee>(BaseUrl + "GetById?id=" + id);
            return View(employee);
        }

        // EDIT - POST
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Employee emp)
        {
            if (!ModelState.IsValid)
            {
                return View(emp);
            }

            var response = await _client.PutAsJsonAsync(BaseUrl + $"Update/{id}", emp);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View(emp);
        }

        // DELETE - GET
        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _client.GetFromJsonAsync<Employee>(BaseUrl + "GetById?id=" + id);
            return View(emp);
        }

        // DELETE - POST
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _client.DeleteAsync(BaseUrl + "Delete?id=" + id);
            return RedirectToAction("Index");
        }

    }
}

