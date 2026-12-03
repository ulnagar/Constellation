namespace Constellation.Presentation.Enrolments.Areas.Enrolments.Pages;

using Application.Models.Auth;
using Constellation.Presentation.Enrolments.Areas.Enrolments.Models;
using Core.Abstractions.Services;
using Core.Models.EnrolmentContext.Application;
using Core.Models.EnrolmentContext.Application.Repositories;
using Core.Models.EnrolmentContext.EnrolmentParent;
using Core.Models.EnrolmentContext.EnrolmentParent.Repositories;
using Core.Models.EnrolmentContext.EnrolmentStudent;
using Core.Models.EnrolmentContext.EnrolmentStudent.Repositories;
using MediatR;
using Microsoft.AspNetCore.Authorization;

[Authorize(Policy = AuthPolicies.IsEnrolmentsPortalUser)]
public class IndexModel : BasePageModel
{
    private readonly ISender _mediator;
    private readonly IEnrolmentParentRepository _parentRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IEnrolmentStudentRepository _studentRepository;
    private readonly IEnrolmentApplicationRepository _applicationRepository;

    public IndexModel(
        ISender mediator,
        IEnrolmentParentRepository parentRepository,
        ICurrentUserService currentUserService,
        IEnrolmentStudentRepository studentRepository,
        IEnrolmentApplicationRepository applicationRepository)
    {
        _mediator = mediator;
        _parentRepository = parentRepository;
        _currentUserService = currentUserService;
        _studentRepository = studentRepository;
        _applicationRepository = applicationRepository;
    }

    public List<EnrolmentStudent> Students { get; set; } = [];
    public List<Application> Applications { get; set; } = [];
    
    public async Task OnGet()
    {
        Guid? userId = await _currentUserService.GetUserId();

        if (userId is null)
            return;
        
        List<EnrolmentParent> parents = await _parentRepository.GetByUserId(userId.Value);

        if (parents.Count == 0 || parents.Count > 1)
            return;

        var students = parents.First().Students;

        Students = students.ToList();

        var studentIds = students.Select(entry => entry.Id).ToList();

        var applications = await _applicationRepository.GetAll();

        applications = applications.Where(entry => studentIds.Contains(entry.StudentId)).ToList();

        Applications = applications;
    }
}