using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.ApiResponse;
using Ratel_Api.Dto.Roles;
using Ratel_Api.Interfaces;
using System.Net;

namespace Ratel_Api.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;
        private readonly ILogger<RoleService> _logger;

        public RoleService(RoleManager<IdentityRole> roleManager, IMapper mapper, ILogger<RoleService> logger)
        {
            _roleManager = roleManager;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<GetRoleDto>> AddAsync(AddRoleDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Adding new role {RoleName}", dto.Name);

            if (await _roleManager.RoleExistsAsync(dto.Name))
                return ApiResponse<GetRoleDto>.Error(HttpStatusCode.BadRequest, "Role already exists");

            var role = new IdentityRole(dto.Name.Trim());
            var result = await _roleManager.CreateAsync(role);

            if (!result.Succeeded)
                return ApiResponse<GetRoleDto>.Error(HttpStatusCode.BadRequest, "Failed to create role");

            return ApiResponse<GetRoleDto>.Success(_mapper.Map<GetRoleDto>(role));
        }

        public async Task<ApiResponse<IEnumerable<GetRoleDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Fetching all roles");

            var roles = await _roleManager.Roles.ToListAsync(cancellationToken);
            if (!roles.Any())
                return ApiResponse<IEnumerable<GetRoleDto>>.Error(HttpStatusCode.NotFound, "No roles found");

            return ApiResponse<IEnumerable<GetRoleDto>>.Success(_mapper.Map<IEnumerable<GetRoleDto>>(roles));
        }

        public async Task<ApiResponse<GetRoleDto>> GetByIdAsync(string id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Fetching role {RoleId}", id);

            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
                return ApiResponse<GetRoleDto>.Error(HttpStatusCode.NotFound, "Role not found");

            return ApiResponse<GetRoleDto>.Success(_mapper.Map<GetRoleDto>(role));
        }

        public async Task<ApiResponse<string>> UpdateAsync(UpdateRoleDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Updating role {RoleId}", dto.Id);

            var role = await _roleManager.FindByIdAsync(dto.Name);
            if (role == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Role not found");

            role.Name = dto.Name.Trim();
            var result = await _roleManager.UpdateAsync(role);

            if (!result.Succeeded)
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "Failed to update role");

            return ApiResponse<string>.Success("Role updated successfully");
        }

        public async Task<ApiResponse<string>> DeleteAsync(string id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Deleting role {RoleId}", id);

            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
                return ApiResponse<string>.Error(HttpStatusCode.NotFound, "Role not found");

            var result = await _roleManager.DeleteAsync(role);
            if (!result.Succeeded)
                return ApiResponse<string>.Error(HttpStatusCode.BadRequest, "Failed to delete role");

            return ApiResponse<string>.Success("Role deleted successfully");
        }
    }

}
