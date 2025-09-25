using MVC.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace MVC.Controllers
{
    public class SellTicketController : Controller
    {
        // GET: SellTicket
        public async Task<ActionResult> Index()
        {
            IEnumerable<mvcSellTicketModel> empList = new List<mvcSellTicketModel>();
            try
            {
                HttpResponseMessage response = await GlobalVariables.WebApiClient.GetAsync("SellTicket");

                if (response.IsSuccessStatusCode)
                {
                    empList = await response.Content.ReadAsAsync<IEnumerable<mvcSellTicketModel>>();
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, "Server error. Please contact administrator. Details: " + errorContent);
                }
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError(string.Empty, "Error connecting to server: " + ex.Message);
            }
            catch (UnsupportedMediaTypeException ex)
            {
                ModelState.AddModelError(string.Empty, "Unsupported media type: " + ex.Message);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred: " + ex.Message);
            }

            return View(empList); // Pass empList to the view
        }
        public ActionResult AddOrEdit(int id = 0)
        {
            if (id == 0)
                return View(new mvcSellTicketModel());
            else
            {
                HttpResponseMessage response = GlobalVariables.WebApiClient.GetAsync("SellTicket/" + id.ToString()).Result;
                return View(response.Content.ReadAsAsync<mvcSellTicketModel>().Result);
            }
        }
        [HttpPost]
        public ActionResult AddOrEdit(mvcSellTicketModel sellTicketdata)
        {
            if (sellTicketdata.SellID == 0)
            {
                HttpResponseMessage response = GlobalVariables.WebApiClient.PostAsJsonAsync("SellTicket", sellTicketdata).Result;
                TempData["SuccessMessage"] = "Saved Successfully";
            }
            else
            {
                HttpResponseMessage response = GlobalVariables.WebApiClient.PostAsJsonAsync("SellTicket/" + sellTicketdata.SellID,
                    sellTicketdata).Result;
                TempData["SuccessMessage"] = "Updated Successfully";
            }
            return RedirectToAction("Index");
        }
        public ActionResult Delete(int id)
        {
            HttpResponseMessage response = GlobalVariables.WebApiClient.DeleteAsync("SellTicket/" + id.ToString()).Result;
            TempData["SuccessMessage"] = "Deleted Successfully";
            return RedirectToAction("Index");
        }
    }
}