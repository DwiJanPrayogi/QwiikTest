using Microsoft.AspNetCore.Mvc;
using BookingApp.DTOs;
using BookingApp.Models;
using System.Linq;

namespace BookingApp.Controllers;


[ApiController]
[Route("[controller]")]
public class AppointmentsController : ControllerBase
{
    private List<AgencyConfig> Configurations = new List<AgencyConfig>
    {
        new AgencyConfig { Id = 1, MaxAppointmentsPerDay = 50 },
        new AgencyConfig { Id = 2, MaxAppointmentsPerDay = 30 },
        new AgencyConfig { Id = 3, MaxAppointmentsPerDay = 100 }
    };

    private List<Holiday> Holidays = new List<Holiday>{
        new Holiday{Date = DateTime.Today, Reason = "1"},
        new Holiday{Date = DateTime.Today.AddDays(-2), Reason = "2"},
        new Holiday{Date = DateTime.Today.AddDays(-4), Reason = "3"},
        new Holiday{Date = DateTime.Today.AddDays(-7), Reason = "4"},
    };

    private List<Appointment> appointments = new List<Appointment>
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

    private readonly ILogger<AppointmentsController> _logger;

    public AppointmentsController(ILogger<AppointmentsController> logger)
    {
        _logger = logger;
    }

    [HttpPost]
    public ActionResult BookAppointment([FromBody] BookingRequest req)
    {
        var config = Configurations.Find(c => c.Id == 1);
        var maxPerDay = config!.MaxAppointmentsPerDay;

        DateTime proposedDate = req.PreferredDate.Date;
        bool slotFound = false;
        int currentToken = 0;

        // Look ahead max 30 days to prevent infinite loops
        for (int i = 0; i < 30; i++)
        {
            // Check if Holiday
            bool isHoliday = Holidays.Any(h => h.Date == proposedDate);
            if (isHoliday)
            {
                proposedDate = proposedDate.AddDays(1);
                continue;
            }

            // Check Capacity
            int count = appointments.Count(a => a.AllocatedDate == proposedDate);
            if (count < maxPerDay)
            {
                slotFound = true;
                currentToken = count + 1;
                break;
            }

            // If full, move to next day
            proposedDate = proposedDate.AddDays(1);
        }

        if (!slotFound)
        {
            return BadRequest("No slots available in the next 30 days.");
        }

        // 3. Create Appointment
        var appointment = new Appointment
        {
            CustomerName = req.CustomerName,
            Phone = req.Phone,
            RequestedDate = req.PreferredDate.Date,
            AllocatedDate = proposedDate,
            TokenNumber = currentToken
        };

        //If using DB
        //_db.Appointments.Add(appointment);
        ///await _db.SaveChangesAsync();

        // 4. Determine Note
        string note = (proposedDate == req.PreferredDate.Date)
            ? "Confirmed for requested date."
            : "Requested date was unavailable. Moved to next available slot.";

        var response = new BookingResponse(
            appointment.Id,
            appointment.CustomerName,
            appointment.AllocatedDate,
            appointment.TokenNumber,
            note
        );

        return Created($"/api/v1/appointments/{appointment.Id}", response);
    }

    [HttpGet("{id}")]
    public IActionResult GetAppointment(Guid id)
    {
        var apt = appointments.Find(a => a.Id == id);
        return apt != null ? Ok(apt) : NotFound();
    }

    [HttpPatch("{id}/status")]
    public IActionResult UpdateStatus(Guid id, [FromBody] string status)
    {
        //IF Using DB
        // var apt = await _db.Appointments.FindAsync(id);
        // if(apt == null) return NotFound();

        // apt.Status = status;
        // await _db.SaveChangesAsync();

        var apt = appointments.Find(a => a.Id == id);
        if (apt == null) return NotFound();

        apt.Status = status;
        return Ok();
    }
}