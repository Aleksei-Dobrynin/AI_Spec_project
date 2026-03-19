using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;

namespace ArchiCRM.Application.Interfaces;

public interface IUserService
{
    Task<PagedResponse<UserListDto>> GetList(PagedRequest request);
    Task<UserDetailDto> GetById(int id);
    Task<UserDetailDto> Create(UserCreateDto dto);
    Task<UserDetailDto> Update(int id, UserUpdateDto dto);
    Task Delete(int id);
    Task<bool> CheckLoginExists(string login, int? excludeUserId);
}
