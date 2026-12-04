using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartHealthcare.Domain.Entities;
using SmartHealthcare.Domain.Enums;
using SmartHealthcare.Domain.ValueObjects;
using SmartHealthcare.Infrastructure.Identity;

namespace SmartHealthcare.Infrastructure.Persistence.DbContext;

public class ApplicationDbSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ILogger<ApplicationDbSeeder> _logger;

    public ApplicationDbSeeder(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ILogger<ApplicationDbSeeder> logger)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        if (_context.Database.IsRelational())
        {
            _logger.LogInformation("Applying database migrations...");
            await _context.Database.MigrateAsync();
            _logger.LogInformation("Database migrations applied successfully.");
        }

        await SeedRolesAsync();
        await SeedSuperAdminAsync();
        await SeedSampleDataAsync();
    }

    private async Task SeedRolesAsync()
    {
        foreach (UserRole role in Enum.GetValues<UserRole>())
        {
            var roleName = role.ToString();
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                var createResult = await _roleManager.CreateAsync(new IdentityRole<Guid>
                {
                    Id = Guid.NewGuid(),
                    Name = roleName,
                    NormalizedName = roleName.ToUpperInvariant()
                });

                if (createResult.Succeeded)
                {
                    _logger.LogInformation("Role {RoleName} seeded successfully.", roleName);
                }
                else
                {
                    _logger.LogError("Failed to seed role {RoleName}: {Errors}",
                        roleName,
                        string.Join(", ", createResult.Errors.Select(e => e.Description)));
                }
            }
        }
    }

    private async Task SeedSuperAdminAsync()
    {
        const string superAdminEmail = "superadmin@smarthealthcare.com";

        var existingSuperAdmin = await _userManager.Users
            .AnyAsync(u => u.Role == UserRole.SuperAdmin || u.Email == superAdminEmail);

        if (existingSuperAdmin)
        {
            return;
        }

        var superAdmin = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = superAdminEmail,
            Email = superAdminEmail,
            EmailConfirmed = true,
            Role = UserRole.SuperAdmin,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(superAdmin, "SuperAdmin123!");
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(superAdmin, UserRole.SuperAdmin.ToString());
            _logger.LogInformation("SuperAdmin user seeded successfully with email: {Email}", superAdminEmail);
        }
        else
        {
            _logger.LogError("Failed to seed SuperAdmin user: {Errors}",
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

    private async Task SeedSampleDataAsync()
    {
        if (await _context.Doctors.AnyAsync())
        {
            return;
        }

        _logger.LogInformation("Starting seeding sample healthcare data (Doctors, Patients, Schedules, Appointments)...");

        var specialties = new[]
        {
            "Cardiology", "Dermatology", "Pediatrics", "Neurology", "Orthopedics",
            "Ophthalmology", "Internal Medicine", "General Surgery", "Psychiatry", "Endocrinology"
        };

        var doctorNames = new (string FirstName, string LastName)[]
        {
            ("Ali", "Rezaei"), ("Sara", "Ahmadi"), ("Mohammad", "Hosseini"), ("Fatemeh", "Moradi"),
            ("Hassan", "Karimi"), ("Maryam", "Kazemi"), ("Hossein", "Mousavi"), ("Zahra", "Hashemi"),
            ("Reza", "Ghasemi"), ("Narges", "Soleimani"), ("Mehdi", "Ebrahimi"), ("Parisa", "Yousefi"),
            ("Amir", "Rostami"), ("Shima", "Shams"), ("Pouya", "Mohammadi"), ("Elham", "Taheri"),
            ("Saeed", "Salimi"), ("Mona", "Khodayari"), ("Kaveh", "Afshar"), ("Roya", "Habibi"),
            ("Farhad", "Golpour"), ("Leila", "Sadeghi"), ("Navid", "Bakhshi"), ("Niloufar", "Jalali"),
            ("Babak", "Ghorbani"), ("Nasrin", "Rahimi"), ("Ehsan", "Shirazi"), ("Taraneh", "Vafaei"),
            ("Danial", "Norouzi"), ("Sepideh", "Farhadi")
        };

        var doctors = new List<Doctor>();

        for (int i = 0; i < doctorNames.Length; i++)
        {
            var (firstName, lastName) = doctorNames[i];
            var email = $"dr.{firstName.ToLowerInvariant()}.{lastName.ToLowerInvariant()}{i + 1}@smarthealthcare.com";
            var phone = $"+98912{3000000 + i:D7}";
            var license = $"MED-{10000 + i}";
            var specialty = specialties[i % specialties.Length];
            var fee = new Money(2500000m + (i * 100000m), "IRR");
            var address = $"Tehran, ValiAsr Ave, Clinic Building No. {i + 10}, Suite {i + 1}";

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Role = UserRole.Doctor,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            var userResult = await _userManager.CreateAsync(user, "Doctor123!");
            if (userResult.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, UserRole.Doctor.ToString());

                var doctor = new Doctor(
                    user.Id,
                    firstName,
                    lastName,
                    new Email(email),
                    new PhoneNumber(phone),
                    new MedicalLicenseNumber(license),
                    specialty,
                    new Money(fee),
                    new Address(address));

                doctors.Add(doctor);
            }
            else
            {
                _logger.LogError("Failed to create doctor user {Email}: {Errors}",
                    email, string.Join(", ", userResult.Errors.Select(e => e.Description)));
            }
        }

        await _context.Doctors.AddRangeAsync(doctors);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Successfully seeded {DoctorCount} doctors.", doctors.Count);

        var scheduleCount = 0;
        foreach (var doctor in doctors)
        {
            doctor.AddSchedule(DayOfWeek.Saturday, new TimeSlot(TimeSpan.FromHours(9), TimeSpan.FromHours(14), 30));
            doctor.AddSchedule(DayOfWeek.Monday, new TimeSlot(TimeSpan.FromHours(10), TimeSpan.FromHours(16), 30));
            doctor.AddSchedule(DayOfWeek.Wednesday, new TimeSlot(TimeSpan.FromHours(14), TimeSpan.FromHours(19), 30));
            scheduleCount += 3;
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation("Successfully seeded {ScheduleCount} doctor schedules.", scheduleCount);

        var patientNames = new (string FirstName, string LastName, Gender Gender)[]
        {
            ("Kian", "Radmanesh", Gender.Male), ("Aida", "Khosravi", Gender.Female),
            ("Saman", "Fathi", Gender.Male), ("Hoda", "Tehrani", Gender.Female),
            ("Arash", "Kamali", Gender.Male), ("Negar", "Shakeri", Gender.Female),
            ("Behnam", "Alavi", Gender.Male), ("Mahsa", "Zamani", Gender.Female),
            ("Farid", "Mirzaei", Gender.Male), ("Samira", "Pourmand", Gender.Female),
            ("Shayan", "Haghighi", Gender.Male), ("Donya", "Pashaei", Gender.Female),
            ("Peyman", "Kashani", Gender.Male), ("Golnaz", "Fallah", Gender.Female),
            ("Milad", "Amini", Gender.Male), ("Bahar", "Davoudi", Gender.Female),
            ("Soroush", "Tabatabaei", Gender.Male), ("Soodabeh", "Nikoo", Gender.Female),
            ("Vahid", "Faraji", Gender.Male), ("Sanaz", "Mohebbi", Gender.Female)
        };

        var patients = new List<Patient>();
        for (int i = 0; i < patientNames.Length; i++)
        {
            var (firstName, lastName, gender) = patientNames[i];
            var email = $"patient.{firstName.ToLowerInvariant()}.{lastName.ToLowerInvariant()}{i + 1}@gmail.com";
            var phone = $"+98935{5000000 + i:D7}";
            var nationalCode = new NationalCode($"{1000000000 + i:D10}");
            var dob = new DateTime(1985 + (i % 20), 1 + (i % 12), 1 + (i % 28), 0, 0, 0, DateTimeKind.Utc);

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Role = UserRole.Patient,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            var userResult = await _userManager.CreateAsync(user, "Patient123!");
            if (userResult.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, UserRole.Patient.ToString());

                var patient = new Patient(
                    user.Id,
                    firstName,
                    lastName,
                    new Email(email),
                    new PhoneNumber(phone),
                    new NationalCode(nationalCode),
                    dob,
                    gender,
                    insuranceNumber: $"INS-{(i + 1) * 9876}",
                    bloodGroup: i % 4 == 0 ? "O+" : (i % 4 == 1 ? "A+" : (i % 4 == 2 ? "B+" : "AB+")));

                patients.Add(patient);
            }
        }

        await _context.Patients.AddRangeAsync(patients);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Successfully seeded {PatientCount} patients.", patients.Count);

        var appointments = new List<Appointment>();
        var random = new Random(42);
        var bookedSlots = new HashSet<(Guid DoctorId, DateTime StartUtc)>();
        var todayUtc = DateTime.UtcNow.Date;

        var candidateDays = Enumerable.Range(-14, 29)
            .Where(offset => offset != 0)
            .Select(offset => todayUtc.AddDays(offset))
            .ToList();

        int attempts = 0;
        while (appointments.Count < 40 && attempts < 500)
        {
            attempts++;
            var doctor = doctors[random.Next(doctors.Count)];
            var patient = patients[random.Next(patients.Count)];
            var targetDate = candidateDays[random.Next(candidateDays.Count)];

            var daySchedules = doctor.GetActiveSchedulesForDate(targetDate);
            if (daySchedules.Count == 0)
            {
                continue;
            }

            var schedule = daySchedules[random.Next(daySchedules.Count)];
            var totalSlots = (int)((schedule.EndTime - schedule.StartTime).TotalMinutes / schedule.SlotDurationMinutes);
            if (totalSlots <= 0)
            {
                continue;
            }

            var slotIndex = random.Next(totalSlots);
            var startTimeUtc = targetDate.Add(schedule.StartTime).AddMinutes(slotIndex * schedule.SlotDurationMinutes);
            var endTimeUtc = startTimeUtc.AddMinutes(schedule.SlotDurationMinutes);

            if (!bookedSlots.Add((doctor.Id, startTimeUtc)))
            {
                continue;
            }

            var reason = (appointments.Count % 3 == 0) ? "Routine checkup and consultation"
                       : (appointments.Count % 3 == 1) ? "Follow-up test results examination"
                       : "Mild symptoms and prescription renewal";

            var appointment = new Appointment(patient.Id, doctor.Id, new DateTimeRange(startTimeUtc, endTimeUtc), reason);

            if (targetDate < todayUtc)
            {
                if (appointments.Count % 4 == 0)
                {
                    appointment.Cancel("Patient requested cancellation due to personal emergency");
                }
                else
                {
                    appointment.Complete();
                }
            }

            appointments.Add(appointment);
        }

        await _context.Appointments.AddRangeAsync(appointments);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Successfully seeded {AppointmentCount} appointments.", appointments.Count);
    }
}
