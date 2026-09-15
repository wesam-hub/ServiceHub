using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceHub.Application.DTOS;
using ServiceHub.Application.Interfaces;
using ServiceHub.Domain.Entities;

namespace ServiceHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestTypesController : ControllerBase
    {
        private readonly IRequestTypeRepository _repository;

        private readonly IValidator<RequestTypeDto> _Validator;

        public RequestTypesController(IRequestTypeRepository repository, IValidator<RequestTypeDto> validator)
        {
            _repository = repository;
            _Validator = validator;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var requestTypes = await _repository.GetAllAsync();

            var result = requestTypes.Select(x =>
                new RequestTypeDto
                {
                    Id = x.Id,
                    Name = x.Name
                });

            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var requestType = await _repository.GetByIdAsync(id);

            

            if (requestType == null)
            {
                return NotFound();
            }

            var result = new RequestTypeDto
            {
                Id = requestType.Id,
                Name = requestType.Name
            };

            return Ok(result);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create(RequestTypeDto dto)
        {
            var validationResult =
             await _Validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var exists = await _repository.ExistsByNameAsync(dto.Name);

            if (exists)
            {
                return BadRequest("Request type already exists.");
            }

            var requestType = new RequestType
            {
                Name = dto.Name
            };

            await _repository.AddAsync(requestType);

            var result = new RequestTypeDto
            {
                Id = requestType.Id,
                Name = requestType.Name
            };

            return Ok(result);
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, RequestTypeDto dto)
        {
            var validationResult =
             await _Validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var existingRequestType = await _repository.GetByIdAsync(id);

            if (existingRequestType == null)
            {
                return NotFound();
            }

            var exists = await _repository.ExistsByNameAsync(dto.Name);

            if (exists && existingRequestType.Name != dto.Name)
            {
                return BadRequest("Request type already exists.");
            }

            existingRequestType.Name = dto.Name;

            var result = new RequestTypeDto
            {
                Id = existingRequestType.Id,
                Name = existingRequestType.Name
            };

            return Ok(result);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var requestType = await _repository.GetByIdAsync(id);

            if (requestType == null)
            {
                return NotFound();
            }

            await _repository.DeleteAsync(requestType);

            return Ok("Request Type removed successfully");
        }
    }
}
