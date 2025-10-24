using Configuration_Task.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Configuration_Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly MySettings _mySettings;

        public ConfigController(IConfiguration configuration, IOptions<MySettings> options)
        {
            _configuration = configuration;
            _mySettings = options.Value;
        }

        [HttpGet]
        public IActionResult GetConfig()
        {
            // Manual reading using IConfiguration
            var manualSettings = new
            {
                ApplicationName = _configuration["MySettings:ApplicationName"],
                Version = _configuration["MySettings:Version"],
                MaxItems = int.Parse(_configuration["MySettings:MaxItems"] ?? "0")
            };

            // Strongly typed settings (Options pattern)
            var optionsSettings = _mySettings;

            return Ok(new
            {
                ManualRead = manualSettings,
                OptionsPattern = optionsSettings
            });
        }
    }
}
