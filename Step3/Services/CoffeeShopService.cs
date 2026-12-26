using Microsoft.AspNetCore.Mvc;
using Step3.Interfaces;

namespace Step3.Services
{

    public class CoffeeShopService : ISingletonCoffee,IScopeCoffee, ITransientCoffee
    {
        private readonly string _coffeeId;

        public CoffeeShopService()
        {
            _coffeeId = Guid.NewGuid().ToString();
        }
        public string GetCoffeeId()
        {
            return _coffeeId;
        }
    }
}
