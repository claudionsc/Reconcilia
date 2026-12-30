using Core.Application.Features.Reconciliations.Commands;
using Core.Application.Features.Reconciliations.Queries;
using Core.Domain.Interfaces;
using Core.Domain.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddReconciliationApplication(this IServiceCollection services)
    {
        services.AddScoped<IReconciliationMatcherService, ReconciliationMatcherService>();
        services.AddScoped<CreateReconciliationHandler>();
        services.AddScoped<ProcessReconciliationHandler>();
        services.AddScoped<GetReconciliationHandler>();
        services.AddScoped<GetReconciliationResultHandler>();
        services.AddScoped<ListReconciliationsHandler>();
        services.AddScoped<IValidator<CreateReconciliationCommand>, CreateReconciliationValidator>();
        services.AddScoped<IValidator<ProcessReconciliationCommand>, ProcessReconciliationValidator>();
        services.AddScoped<IValidator<GetReconciliationQuery>, GetReconciliationQueryValidator>();
        services.AddScoped<IValidator<GetReconciliationResultQuery>, GetReconciliationResultQueryValidator>();
        services.AddScoped<IValidator<ListReconciliationsQuery>, ListReconciliationsQueryValidator>();
        return services;
    }
}
