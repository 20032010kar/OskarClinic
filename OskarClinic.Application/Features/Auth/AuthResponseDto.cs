using System;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Features.Auth;

public class AuthResponseDto
{
    public Guid UserId{get;set;}
    public string Email{get;set;}=string.Empty;
    public string FullName {get;set;}=string.Empty;
    public Role Role{get;set;}
    public string Token{get;set;}=string.Empty;

}
