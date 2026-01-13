using Microsoft.AspNetCore.Mvc;
using BookingApp.DTOs;
using BookingApp.Models;
using System.Linq;

namespace BookingApp.Controllers;


[ApiController]
[Route("[controller]")]
public class AgencyController : ControllerBase
{
    private List<AgencyConfig> Configurations = new List<AgencyConfig>
    {
        new AgencyConfig { Id = 1, MaxAppointmentsPerDay = 50 },
        new AgencyConfig { Id = 2, MaxAppointmentsPerDay = 30 },
        new AgencyConfig { Id = 3, MaxAppointmentsPerDay = 100 }
    };

    private List<Appointment> Appointments = new List<Appointment>
    {
    new Appointment
    {
        Id = Guid.NewGuid(),
        CustomerName = "John Smith",
        Phone = "555-0101",
        RequestedDate = DateTime.Now.AddDays(-2),
        AllocatedDate = DateTime.Now.AddDays(1),
        TokenNumber = 101,
        Status = "CONFIRMED"
    },
    new Appointment
    {
        Id = Guid.NewGuid(),
        CustomerName = "Sarah Jenkins",
        Phone = "555-0102",
        RequestedDate = DateTime.Now.AddDays(-1),
        AllocatedDate = DateTime.Now.AddDays(1),
        TokenNumber = 102,
        Status = "PENDING"
    },
    new Appointment
    {
        Id = Guid.NewGuid(),
        CustomerName = "Michael Brown",
        Phone = "555-0103",
        RequestedDate = DateTime.Now,
        AllocatedDate = DateTime.Now.AddDays(2),
        TokenNumber = 103,
        Status = "CONFIRMED"
    },
    new Appointment
    {
        Id = Guid.NewGuid(),
        CustomerName = "Emily Davis",
        Phone = "555-0104",
        RequestedDate = DateTime.Now.AddHours(-5),
        AllocatedDate = DateTime.Now.AddDays(3),
        TokenNumber = 104,
        Status = "CANCELLED"
    }
    };

    private readonly ILogger<AgencyController> _logger;

    public AgencyController(ILogger<AgencyController> logger)
    {
        _logger = logger;
    }

        [HttpGet("queue")]
        public IActionResult GetQueue([FromQuery] DateTime date)
        {
            var targetDate = date.Date;

            //If using DB
            // var appointments = await _db.Appointments
            //     .Where(a => a.AllocatedDate == targetDate)
            //     .OrderBy(a => a.TokenNumber)
            //     .ToListAsync();

            //var config = await _db.Configurations.FindAsync(1) ?? new AgencyConfig();
            
            var appointments = Appointments
                 .Where(a => a.AllocatedDate == targetDate)
                 .OrderBy(a => a.TokenNumber).ToList();

            var config = Configurations.Find(c => c.Id == 1);

            var response = new
            {
                Date = targetDate,
                TotalAppointments = appointments.Count,
                MaxCapacity = config.MaxAppointmentsPerDay,
                RemainingCapacity = config.MaxAppointmentsPerDay - appointments.Count,
                Queue = appointments
            };

            return Ok(response);
        }
}