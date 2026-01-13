using Microsoft.AspNetCore.Mvc;
using BookingApp.DTOs;
using BookingApp.Models;
using System.Linq;

namespace BookingApp.Controllers;


[ApiController]
[Route("[controller]")]
public class AdminController : ControllerBase
{
    private List<AgencyConfig> Configurations = new List<AgencyConfig>
    {
        new AgencyConfig { Id = 1, MaxAppointmentsPerDay = 50 },
        new AgencyConfig { Id = 2, MaxAppointmentsPerDay = 30 },
        new AgencyConfig { Id = 3, MaxAppointmentsPerDay = 100 }
    };

    private List<Holiday> Holidays = new List<Holiday>{
        new Holiday{Date = DateTime.Today, Reason = "1"},
        new Holiday{Date = DateTime.Today, Reason = "2"},
        new Holiday{Date = DateTime.Today, Reason = "3"},
        new Holiday{Date = DateTime.Today, Reason = "4"},
    };

    private readonly ILogger<AdminController> _logger;

    public AdminController(ILogger<AdminController> logger)
    {
        _logger = logger;
    }

    [HttpPut("config")]
    public IActionResult SetConfig([FromBody] ConfigRequest req)
    {
        var config =  Configurations.FirstOrDefault(x => x.Id == 1);
        config.MaxAppointmentsPerDay = req.MaxAppointmentsPerDay;
        return Ok("Configuration updated");
    }

    [HttpPost("holidays")]
    public IActionResult AddHoliday([FromBody] HolidayRequest req)
    {
        var holiday = new Holiday { Date = req.Date.Date, Reason = req.Reason };
        return Created("", holiday);
    }

    [HttpGet("holidays")]
    public IActionResult GetHolidays()
    {
        return Ok(Holidays);
    }
}