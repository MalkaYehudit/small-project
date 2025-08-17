
using Microsoft.AspNetCore.Mvc;
using CallProject.Services;
namespace CallProject.Controllers
{

    public class CallController : Controller
    {
        private readonly CallService _callService;

        public CallController(CallService callService)
        {
            _callService = callService;
        }

        // דף ראשי – מציג רשימת מסעדות עם סך זמן שיחות
        public IActionResult Index()
        {
            var data = _callService.GetRestaurantsWithTotalCalls();
            return View(data);
        }

        // AJAX – מחזיר JSON של השיחות למסעדה ספציפית
        [HttpGet]
        public JsonResult GetRestaurantCalls(string phoneNumber)
        {
            var calls = _callService.GetCallsForRestaurant(phoneNumber);
            return Json(calls);
        }
    }

}
