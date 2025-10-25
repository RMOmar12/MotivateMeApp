using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using MotivateMe.Services;
using MotivateMe.Models;
namespace MotivateMe.Controllers
{
    [Route("quote/")]
    [ApiController]
    public class QuoteController : Controller
    {
     
        private readonly QuoteService _quoteService; 

        public QuoteController (QuoteService quoteService)
        {
            _quoteService = quoteService;
        }

        [HttpGet("random")]
        public async Task<ActionResult> GetRandomQuote()
        {
            var quote = await _quoteService.GerRandomQuoteAsync();
            var backgroundUrl = await _quoteService.GetDailyBackgroundAsync();
            if (quote == null)
            {
                return Ok(new
                {
                    error = "You’ve reached the maximum number of quotes allowed. Please try again later."
                });
            }

            return Ok(new
            {
                quote,
                backgroundUrl
            });
        }

        //[HttpGet("bg")]
        //public async Task<ActionResult> GetBG() 
        //{
        //    var backgroundUrl = _quoteService.getDailyBackground();

        //    return Ok(backgroundUrl);
        //}
    }
}
