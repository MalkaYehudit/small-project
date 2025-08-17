
using System.Linq;
using CallProject.Repositories;
using CallProject.Models;

namespace CallProject.Services
{
 

    public class CallService
    {
        private readonly IJsonRepository<Restaurant> _restaurantRepo;
        private readonly IJsonRepository<Call> _callRepo;

        public CallService(IJsonRepository<Restaurant> restaurantRepo, IJsonRepository<Call> callRepo)
        {
            _restaurantRepo = restaurantRepo;
            _callRepo = callRepo;
        }

        // מחזיר רשימת מסעדות עם סך זמן השיחות, ממוינת
        public List<RestaurantWithTotalCall> GetRestaurantsWithTotalCalls()
        {
            var restaurants = _restaurantRepo.GetAll();
            var calls = _callRepo.GetAll();

            return restaurants.Select(r => new RestaurantWithTotalCall
            {
                IdName = r.IdName,
                PhoneNumber = r.PhoneNumber,
                TotalCallTime = calls.Where(c => c.PhoneNumber == r.PhoneNumber).Sum(c => c.CallTime)
            })
            .OrderByDescending(r => r.TotalCallTime)
            .ToList();
        }

        // מחזיר רשימת שיחות לפי מספר טלפון
        public List<Call> GetCallsForRestaurant(string phoneNumber)
        {
            var calls = _callRepo.GetAll();
            return calls.Where(c => c.PhoneNumber == phoneNumber).ToList();
        }
    }

}
