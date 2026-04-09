using LaDoces.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace LaDoces.Services;

public interface IUserService
{
    Task<UsuarioVM> GetUsuarioLogado();
    Task<SignInResult> Login(LoginVM login);
    Task Logout();
}
