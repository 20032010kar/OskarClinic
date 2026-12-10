using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using OskarClinic.Application.AuthInterfaces;
using OskarClinic.Application.Features.AuthInterfaces;
using OskarClinic.Application.Interfaces;
using OskarClinic.Application.Services;

namespace OskarClinic.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<IAdmissionService, AdmissionService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPetService, PetService>();
        services.AddScoped<IProcedureService, ProcedureService>();
        services.AddScoped<ITreatmentRoomService, TreatmentRoomService>();

        return services;
    }
}