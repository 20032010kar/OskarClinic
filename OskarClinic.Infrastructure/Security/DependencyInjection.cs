using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OskarClinic.Application.AuthInterfaces;
using OskarClinic.Application.Features.AuthInterfaces;
using OskarClinic.Application.Interfaces;
using OskarClinic.Infrastructure.Email;
using OskarClinic.Infrastructure.Persistence;
using OskarClinic.Infrastructure.Persistence.Repositories;

namespace OskarClinic.Infrastructure.Security;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=oskarclinic.db";

        services.AddDbContext<DataContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPetRepository, PetRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IAdmissionRepository, AdmissionRepository>();
        services.AddScoped<IProcedureRepository, ProcedureRepository>();
        services.AddScoped<ITreatmentRoomRepository, TreatmentRoomRepository>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        services.Configure<EmailOptions>(configuration.GetSection(EmailOptions.SectionName));
        services.AddTransient<IEmailService, SmtpEmailService>();

        return services;
    }
}