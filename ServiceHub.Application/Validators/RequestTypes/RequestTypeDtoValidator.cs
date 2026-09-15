using FluentValidation;
using ServiceHub.Application.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceHub.Application.Validators.RequestTypes
{
    public class RequestTypeDtoValidator : AbstractValidator<RequestTypeDto>
    {
        public RequestTypeDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Request type name is required.")
                .MaximumLength(100)
                .WithMessage("Request type name cannot exceed 100 characters.");
        }
    }
}
