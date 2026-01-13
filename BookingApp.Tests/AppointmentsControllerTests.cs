using Microsoft.AspNetCore.Mvc;
using BookingApp.DTOs;
using BookingApp.Models;
using BookingApp.Data;
using System.Linq;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using BookingApp.Controllers;
using Microsoft.Extensions.Logging;
using Moq;

namespace BookingApp.Tests;

public class AppointmentsControllerTests
{
    // Helper to create a fresh DB for every test to prevent data collision
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Unique name per test
                .Options;
            
            var dbContext = new AppDbContext(options);
            
            // Seed Default Config (Max 2 for easy testing)
            dbContext.Configurations.Add(new AgencyConfig { Id = 1, MaxAppointmentsPerDay = 2 });
            dbContext.SaveChanges();
            
            return dbContext;
        }

        [Fact]
        public void BookAppointment_ShouldReturnToken1_WhenDayIsEmpty()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            var logger = new Mock<ILogger<AppointmentsController>>();
            var controller = new AppointmentsController(logger.Object);
            var req = new BookingRequest("John Doe", "555-0100", new DateTime(2023, 11, 1));

            // Act
            var result = controller.BookAppointment(req);

            // Assert
            var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
            var response = createdResult.Value.Should().BeOfType<BookingResponse>().Subject;

            response.TokenNumber.Should().Be(1);
            response.AllocatedDate.Should().Be(new DateTime(2023, 11, 1));
            response.Note.Should().Contain("Confirmed");
        }

        [Fact]
        public void BookAppointment_ShouldSkipHoliday_WhenPreferredDateIsHoliday()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            // Add a holiday on Nov 1st
            db.Holidays.Add(new Holiday { Date = new DateTime(2023, 11, 1), Reason = "Test Holiday" });
            db.SaveChanges();

            var logger = new Mock<ILogger<AppointmentsController>>();
            var controller = new AppointmentsController(logger.Object);
            var req = new BookingRequest("Jane Doe", "555-0101", new DateTime(2023, 11, 1));

            // Act
            var result = controller.BookAppointment(req);

            // Assert
            var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
            var response = createdResult.Value.Should().BeOfType<BookingResponse>().Subject;

            // Should have moved to Nov 2nd
            response.AllocatedDate.Should().Be(new DateTime(2023, 11, 2));
            response.TokenNumber.Should().Be(1);
            response.Note.Should().Contain("Moved to next available slot");
        }

        [Fact]
        public void BookAppointment_ShouldSpillOverToNextDay_WhenCapacityIsReached()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            // Max capacity is set to 2 in the Helper method.
            // Let's fill up Nov 1st.
            db.Appointments.AddRange(new List<Appointment>
            {
                new Appointment { Id = Guid.NewGuid(), AllocatedDate = new DateTime(2023, 11, 1), TokenNumber = 1 },
                new Appointment { Id = Guid.NewGuid(), AllocatedDate = new DateTime(2023, 11, 1), TokenNumber = 2 }
            });
            db.SaveChanges();

            var logger = new Mock<ILogger<AppointmentsController>>();
            var controller = new AppointmentsController(logger.Object);
            var req = new BookingRequest("Spillover Sam", "555-0102", new DateTime(2023, 11, 1));

            // Act
            var result = controller.BookAppointment(req);

            // Assert
            var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
            var response = createdResult.Value.Should().BeOfType<BookingResponse>().Subject;

            // Nov 1st was full (2/2), so should move to Nov 2nd
            response.AllocatedDate.Should().Be(new DateTime(2023, 11, 2));
            response.TokenNumber.Should().Be(1);
        }

        [Fact]
        public void BookAppointment_ShouldHandleComplexSpillover_FullThenHoliday()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            
            // Scenario: 
            // Nov 1st = Full (2/2)
            // Nov 2nd = Holiday
            // Result should be Nov 3rd
            
            db.Appointments.AddRange(new List<Appointment>
            {
                new Appointment { Id = Guid.NewGuid(), AllocatedDate = new DateTime(2023, 11, 1), TokenNumber = 1 },
                new Appointment { Id = Guid.NewGuid(), AllocatedDate = new DateTime(2023, 11, 1), TokenNumber = 2 }
            });
            
            db.Holidays.Add(new Holiday { Date = new DateTime(2023, 11, 2), Reason = "Day Off" });
            db.SaveChanges();

            var logger = new Mock<ILogger<AppointmentsController>>();
            var controller = new AppointmentsController(logger.Object);
            var req = new BookingRequest("Complex Carl", "555-0103", new DateTime(2023, 11, 1));

            // Act
            var result = controller.BookAppointment(req);

            // Assert
            var createdResult = result.Should().BeOfType<CreatedResult>().Subject;
            var response = createdResult.Value.Should().BeOfType<BookingResponse>().Subject;

            response.AllocatedDate.Should().Be(new DateTime(2023, 11, 3));
            response.TokenNumber.Should().Be(1);
        }
}

// ==========================================
// Additional Tests for Agency Queue View
// ==========================================
public class AgencyControllerTests
{
    private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var dbContext = new AppDbContext(options);
            dbContext.Configurations.Add(new AgencyConfig { Id = 1, MaxAppointmentsPerDay = 5 });
            dbContext.SaveChanges();
            return dbContext;
        }

        [Fact]
        public void GetQueue_ShouldReturnOnlySpecificDate()
        {
            // Arrange
            var db = GetInMemoryDbContext();
            db.Appointments.AddRange(new List<Appointment>
            {
                new Appointment { Id = Guid.NewGuid(), CustomerName = "A", AllocatedDate = new DateTime(2023, 11, 1), TokenNumber = 1 },
                new Appointment { Id = Guid.NewGuid(), CustomerName = "B", AllocatedDate = new DateTime(2023, 11, 2), TokenNumber = 1 } // Different day
            });
            db.SaveChanges();

            var logger = new Mock<ILogger<AgencyController>>();
            var controller = new AgencyController(logger.Object);

            // Act
            var result = controller.GetQueue(new DateTime(2023, 11, 1));

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            
            // We need to use reflection or dynamic because the return type is Anonymous Object in the controller
            // Alternatively, create a DTO for the queue response to make testing easier. 
            // For now, we cast to dynamic.
            var data = (dynamic)okResult.Value!;

            ((int)data.TotalAppointments).Should().Be(1);
            ((IEnumerable<Appointment>)data.Queue).Should().ContainSingle(a => a.CustomerName == "A");
        }
}
