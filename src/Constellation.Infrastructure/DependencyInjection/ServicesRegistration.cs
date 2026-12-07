#pragma warning disable CA1062
namespace Microsoft.Extensions.DependencyInjection;

using Caching.Memory;
using Constellation.Application.Clock;
using Constellation.Application.Domains.Import.Interfaces;
using Constellation.Application.Interfaces.Configuration;
using Constellation.Application.Interfaces.Jobs;
using Constellation.Application.Interfaces.Repositories;
using Constellation.Application.Interfaces.Services;
using Constellation.Core.Abstractions.Clock;
using Constellation.Infrastructure.Caches.AuthenticatorMetadata;
using Constellation.Infrastructure.ExternalServices.Teams;
using Constellation.Infrastructure.Idempotence;
using Constellation.Infrastructure.Identity.Authorization;
using Constellation.Infrastructure.Jobs;
using Constellation.Infrastructure.Persistence.ConstellationContext;
using Constellation.Infrastructure.Persistence.ConstellationContext.Interceptors;
using Constellation.Infrastructure.Persistence.ConstellationContext.Repositories;
using Constellation.Infrastructure.Persistence.EnrolmentContext;
using Constellation.Infrastructure.Persistence.EnrolmentContext.Interceptors;
using Constellation.Infrastructure.Persistence.EnrolmentContext.Repositories;
using Constellation.Infrastructure.Persistence.Shared.Interceptors;
using Constellation.Infrastructure.Persistence.TrackItContext;
using Constellation.Infrastructure.Services;
using Constellation.Infrastructure.Templates.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Scrutor;
using Serilog;

public static class ServicesRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        // Add Scanner Matching Middleware
        services.AddOptions<ScannerBlocklistOptions>();
        services.Configure<ScannerBlocklistOptions>(configuration.GetSection(ScannerBlocklistOptions.SectionName));

        // Add Logging
        services.AddSingleton(Log.Logger);

        // Add ConstellationDbContext

        services.AddSingleton<ConvertDomainEventsToOutboxMessagesInterceptor>();
        services.AddSingleton<UpdateAuditableEntitiesInterceptor>();
        services.AddSingleton<CreateAuditLogEntitiesInterceptor>();

        services.AddDbContextFactory<ConstellationDbContext>(
            (sp, options) =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("ConstellationConnection"),
                    b =>
                    {
                        b.MigrationsAssembly(typeof(ConstellationDbContext).Assembly.FullName);
                        b.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                        b.CommandTimeout(120); // Increased command timeout to allow migrations to complete. May not be necessary after Term 1 2024.
                    });

                options.EnableSensitiveDataLogging();

                options.AddInterceptors(new List<IInterceptor> {
                            sp.GetRequiredService<UpdateAuditableEntitiesInterceptor>(),
                            sp.GetRequiredService<ConvertDomainEventsToOutboxMessagesInterceptor>(),
                            sp.GetRequiredService<CreateAuditLogEntitiesInterceptor>()
                        });

            });

        services.AddScoped<ConstellationDbContext>(sp =>
            sp.GetRequiredService<IDbContextFactory<ConstellationDbContext>>().CreateDbContext());
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Add TrackIt Context

        services.AddDbContext<TrackItContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("TrackItConnection"));
        });

        services.AddScoped<ITrackItSyncJob, TrackItSyncJob>();

        // Add EnrolmentDbContext

        services.AddSingleton<AuditInterceptor>();

        services.AddDbContextFactory<EnrolmentDbContext>((sp, options) =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("EnrolmentConnection"),
                b =>
                {
                    b.MigrationsAssembly(typeof(EnrolmentDbContext).Assembly.FullName);
                    b.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                    b.CommandTimeout(120);
                });

            options.EnableSensitiveDataLogging();

            options.AddInterceptors(new List<IInterceptor>
            {
                sp.GetRequiredService<AuditInterceptor>(),
                sp.GetRequiredService<ConvertDomainEventsToOutboxMessagesInterceptor>()
            });
        });

        services.AddScoped<EnrolmentDbContext>(sp =>
            sp.GetRequiredService<IDbContextFactory<EnrolmentDbContext>>().CreateDbContext());

        services.Decorate(typeof(INotificationHandler<>), typeof(IdempotentDomainEventHandler<>));

        // Add Hangfire Jobs

        services.AddScoped<IAbsenceMonitorJob, AbsenceMonitorJob>();
        services.AddScoped<IAbsenceProcessingJob, AbsenceProcessingJob>();
        services.AddScoped<IAssignmentSubmissionJob, AssignmentSubmissionJob>();
        services.AddScoped<IAttachmentManagementJob, AttachmentManagementJob>();
        services.AddScoped<IAttendanceReportJob, AttendanceReportJob>();
        services.AddScoped<IAwardDigestJob, AwardDigestJob>();
        services.AddScoped<IClassMonitorJob, ClassMonitorJob>();
        services.AddScoped<IEnrolmentTimingJob, EnrolmentTimingJob>();
        services.AddScoped<IEnrolmentUserManagementJob, EnrolmentUserManagementJob>();
        services.AddScoped<IGroupTutorialExpiryScanJob, GroupTutorialExpiryScanJob>();
        services.AddScoped<ILessonNotificationsJob, LessonNotificationsJob>();
        services.AddScoped<ILessonUpdateJob, LessonUpdateJob>();
        services.AddScoped<IMandatoryTrainingScanJob, MandatoryTrainingScanJob>();
        services.AddScoped<ICanvasAccessAuditJob, CanvasAccessAuditJob>();
        services.AddScoped<IProcessOutboxMessagesJob, ProcessOutboxMessagesJob>();
        services.AddScoped<IProcessQueuedMessagesJob, ProcessQueuedMessagesJob>();
        services.AddScoped<IProcessScheduledReportsJob, ProcessScheduledReportsJob>();
        services.AddScoped<IProcessTrackingEventsJob, ProcessTrackingEventsJob>();
        services.AddScoped<IRollMarkingReportJob, RollMarkingReportJob>();
        services.AddScoped<ISchoolRegisterJob, SchoolRegisterJob>();
        services.AddScoped<ISentralAttendancePercentageSyncJob, SentralAttendancePercentageSyncJob>();
        services.AddScoped<ISentralAwardSyncJob, SentralAwardSyncJob>();
        services.AddScoped<ISentralFamilyDetailsSyncJob, SentralFamilyDetailsSyncJob>();
        services.AddScoped<ISentralDetailsSyncJob, SentralDetailsSyncJob>();
        services.AddScoped<ISentralReportSyncJob, SentralReportSyncJob>();
        services.AddScoped<ITeamsAccessAuditJob, TeamsAccessAuditJob>();
        services.AddScoped<ITrackItSyncJob, TrackItSyncJob>();
        services.AddScoped<IUserManagerJob, UserManagerJob>();
        services.AddScoped<ISentralComplianceScanJob, SentralComplianceScanJob>();

        services.AddScoped(typeof(IJobDispatcherService<>), typeof(JobDispatcherService<>));

        // Add External Service gateways
        
        services.AddCanvasExternalService(configuration);
        services.AddDoEDataServicesGateway(configuration);
        services.AddEmailExternalService(configuration);
        services.AddNetworkStatisticsExternalService(configuration);
        services.AddSentralExternalService(configuration);
        services.AddSmsExternalService(configuration, environment);
        services.AddTeamsExternalService(configuration);
        services.AddTeamsNotificationsService(configuration);
        services.AddLissServer(configuration, environment);
        services.AddFileSystemService(configuration);

        // Add Email Template Engine

        services.AddScoped<IRazorViewToStringRenderer, RazorViewToStringRenderer>();

        // Add Import Cache
        services.AddMemoryCache(options =>
        {
            options.SizeLimit = 50_000;
        });
        services.AddSingleton<IImportStagingCache, ImportStagingCache>();

        // Add Passkey Provider Metadata Cache
        services.AddSingleton<IAuthenticatorMetadataCache, AuthenticatorMetadataCache>();
        services.AddScoped<IAuthenticatorMetadataLoader, AuthenticatorMetadataLoader>();

        // Add Constellation repositories

        services.Scan(selector =>
            selector.FromAssemblies(
                Constellation.Application.AssemblyReference.Assembly,
                Constellation.Infrastructure.AssemblyReference.Assembly)
            .AddClasses(classes => classes.InNamespaceOf<UnitOfWork>(), false)
            .UsingRegistrationStrategy(RegistrationStrategy.Skip)
            .AsMatchingInterface()
            .WithScopedLifetime());

        // Add Enrolment repositories
        services.Scan(selector =>
            selector.FromAssemblies(Constellation.Infrastructure.AssemblyReference.Assembly)
                .AddClasses(classes => classes.InNamespaceOf<EnrolmentUnitOfWork>(), false)
                .UsingRegistrationStrategy(RegistrationStrategy.Skip)
                .AsMatchingInterface()
                .WithScopedLifetime());

        // Add ImportRowMapper services
        services.Scan(selector =>
            selector.FromAssemblies(Constellation.Infrastructure.AssemblyReference.Assembly)
                .AddClasses(classes => classes.AssignableTo(typeof(IImportRowMapper<,>)), false)
                .AsImplementedInterfaces()
                .WithScopedLifetime());

        // Add remaining services
        services.Scan(selector =>
            selector.FromAssemblies(
                Constellation.Application.AssemblyReference.Assembly,
                Constellation.Infrastructure.AssemblyReference.Assembly)
            .AddClasses(classes => classes.InNamespaceOf<AppSettingsService>(), false)
            .UsingRegistrationStrategy(RegistrationStrategy.Skip)
            .AsImplementedInterfaces()
            //.AsMatchingInterface()
            .WithScopedLifetime());
        
        // Explicitly register transient IDateTimeProvider

        services.AddTransient<IDateTimeProvider, DateTimeProvider>();

        // Register the IMemoryCache for the Authorization functions
        services.AddKeyedSingleton<IMemoryCache>("AuthPermissions", (sp, key) =>
            new MemoryCache(new MemoryCacheOptions())); // no SizeLimit — small, self-limiting by role count
        
        // Register the IMemoryCache for the Authorization functions
        services.AddKeyedSingleton<IMemoryCache>("AuthService", (sp, key) =>
            new MemoryCache(new MemoryCacheOptions())); // no SizeLimit — small, self-limiting by role count

        return services;
    }

    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();

        services.AddScoped<IAuthorizationHandler, OwnsTrainingCompletionRecordByRoute>();
        services.AddScoped<IAuthorizationHandler, HasRequiredMandatoryTrainingModulePermissions>();
        services.AddScoped<IAuthorizationHandler, OwnsTrainingCompletionRecordByResource>();
        services.AddScoped<IAuthorizationHandler, IsCurrentTeacherAddedToTutorial>();
        services.AddScoped<IAuthorizationHandler, HasRequiredGroupTutorialModulePermissions>();
        services.AddScoped<IAuthorizationHandler, IsAssignedToActionByResource>();
        services.AddScoped<IAuthorizationHandler, HasWorkflowEditPermissions>();
        services.AddScoped<IAuthorizationHandler, IsAssignedToActionByRoute>();
        services.AddScoped<IAuthorizationHandler, HasActiveParentRecord>();
        services.AddScoped<IAuthorizationHandler, HasActiveContactAssignmentToCurrentPartnerSchool>();
        services.AddScoped<IAuthorizationHandler, HasAdminUserPrivileges>();
        services.AddScoped<IAuthorizationHandler, HasActiveStaffRecord>();
        services.AddScoped<IAuthorizationHandler, IsActiveStudent>();
        services.AddScoped<IAuthorizationHandler, IsParentLinkedToApplicationByRoute>();

        return services;
    }
}
