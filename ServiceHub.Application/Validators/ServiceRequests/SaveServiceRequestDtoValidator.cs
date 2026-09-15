using FluentValidation;
using ServiceHub.Application.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Application.Validators.ServiceRequests
{
    public class SaveServiceRequestDtoValidator : AbstractValidator<SaveServiceRequestDto>
    {
        public SaveServiceRequestDtoValidator()
        {
            RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(200)
            .WithMessage("Title cannot exceed 200 characters.");

            RuleFor(x => x.Description)
                    .NotEmpty()
                    .WithMessage("Description is required.")
                    .MaximumLength(1000)
                    .WithMessage("Description cannot exceed 1000 characters.");

            RuleFor(x => x.RequestTypeId)
                    .GreaterThan(0)
                    .WithMessage("Request type is required.");
        }
    }
}
