using MVC.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace MVC.Controllers
{
    public class PartnerController : Controller
    {
        // GET: Partner
        public async Task<ActionResult> Index()
        {
            IEnumerable<mvcPartnerModel> empList = new List<mvcPartnerModel>();
            try
            {
                HttpResponseMessage response = await GlobalVariables.WebApiClient.GetAsync("Partner");

                if (response.IsSuccessStatusCode)
                {
                    empList = await response.Content.ReadAsAsync<IEnumerable<mvcPartnerModel>>();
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
                 return View(new mvcPartnerModel());
            else
            {
                HttpResponseMessage response = GlobalVariables.WebApiClient.GetAsync("Partner/"+id.ToString()).Result;
                return View(response.Content.ReadAsAsync<mvcPartnerModel>().Result);
            }
        }
        [HttpPost]
        public ActionResult AddOrEdit(mvcPartnerModel partner)
        {
            if (partner.PartnerID == 0)
            {
                HttpResponseMessage response = GlobalVariables.WebApiClient.PostAsJsonAsync("Partner", partner).Result;
                TempData["SuccessMessage"] = "Saved Successfully";
            }
            else
            {
                HttpResponseMessage response = GlobalVariables.WebApiClient.PostAsJsonAsync("Partner/"+ partner.PartnerID,
                    partner).Result;
                TempData["SuccessMessage"] = "Updated Successfully";
            }
            return RedirectToAction("Index");
        }
        public ActionResult Delete(int id)
        {
            HttpResponseMessage response = GlobalVariables.WebApiClient.DeleteAsync("Partner/"+id.ToString()).Result;
            TempData["SuccessMessage"] = "Deleted Successfully";
            return RedirectToAction("Index");
        }
    }
}
