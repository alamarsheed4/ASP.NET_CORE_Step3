using Step3.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Step3.Services;

namespace Step3.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class CoffeeShopController : ControllerBase
    {

        private ISingletonCoffee _singletonCoffee1;
        private ISingletonCoffee _singletonCoffee2;


        private IScopeCoffee _scopedCoffee1;
        private IScopeCoffee _scopedCoffee2;

        private ITransientCoffee _transientCoffee1;
        private ITransientCoffee _transientCoffee2;


        // same
        //                                           new CoffeeService() ,         new CoffeeService() 
        public CoffeeShopController(
            ISingletonCoffee singleton1,
            ISingletonCoffee singleton2,
            IScopeCoffee scopedCoffee1,
            IScopeCoffee scopedCoffee2,
            ITransientCoffee transientCoffee1,
            ITransientCoffee transientCoffee2)
        {
            _singletonCoffee1 = singleton1;
            _singletonCoffee2 = singleton2;

            _scopedCoffee1 = scopedCoffee1;
            _scopedCoffee2 = scopedCoffee2;

            _transientCoffee1 = transientCoffee1;
            _transientCoffee2 = transientCoffee2;



        }


        [HttpGet]
        [Route("GetCoffee")]
        public IActionResult GetCoffee()
        {
            var singletonResult = new CoffeeType()
            {
                cup1 = _singletonCoffee1.GetCoffeeId(),  //Madan
                cup2 = _singletonCoffee2.GetCoffeeId()   //MF
            };


            var ScopedResult = new CoffeeType()
            {
                cup1 = _scopedCoffee1.GetCoffeeId(),   //Madan
                cup2 = _scopedCoffee2.GetCoffeeId()    //Krishna
            };

            var TransientResult = new CoffeeType()
            {
                cup1 = _transientCoffee1.GetCoffeeId(),   //Madan
                cup2 = _transientCoffee2.GetCoffeeId()    //Krishna
            };


            var FinalResult = new { singletonResult, ScopedResult, TransientResult };

            return Ok(FinalResult);
        }

    }

    public class CoffeeType
    {
        public string cup1 { get; set; }
        public string cup2 { get; set; }
    }


}