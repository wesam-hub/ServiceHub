using Moq;
using ServiceHub.Application.Common.Results;
using ServiceHub.Application.Interfaces;
using ServiceHub.Domain.Constants;
using ServiceHub.Domain.Entities;
using Xunit;

public class ServiceRequestWorkflowServiceTests
{
    [Fact]
    public async Task StartAsync_WhenRequestIsAssignedToTechnician_ShouldStartRequest()
    {
        // Arrange

        var repositoryMock =
            new Mock<IServiceRequestRepository>();

        var userServiceMock =
            new Mock<IUserService>();

        var serviceRequest = new ServiceRequest
        {
            Id = 1,
            StatusId = RequestStatusIds.Assigned,
            AssignedTechnicianId = "tech-1"
        };

        repositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(serviceRequest);

        var workflowService =
            new ServiceRequestWorkflowService(
                repositoryMock.Object,
                userServiceMock.Object);


        // Act

        var result =
            await workflowService.StartAsync(
                1,
                "tech-1");


        // Assert

        Assert.True(result.IsSuccess);

        Assert.Equal(
            RequestStatusIds.InProgress,
            serviceRequest.StatusId);
    }


    [Fact]
    public async Task StartAsync_WhenTechnicianIsNotAssigned_ShouldFail()
    {
        // Arrange

        var repositoryMock =
            new Mock<IServiceRequestRepository>();

        var userServiceMock =
            new Mock<IUserService>();

        var serviceRequest = new ServiceRequest
        {
            Id = 1,
            StatusId = RequestStatusIds.Assigned,
            AssignedTechnicianId = "tech-1"
        };

        repositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(serviceRequest);

        var workflowService =
            new ServiceRequestWorkflowService(
                repositoryMock.Object,
                userServiceMock.Object);


        // Act

        var result =
            await workflowService.StartAsync(
                1,
                "tech-2");


        // Assert

        Assert.False(result.IsSuccess);

        Assert.Equal(
            RequestStatusIds.Assigned,
            serviceRequest.StatusId);
    }
}