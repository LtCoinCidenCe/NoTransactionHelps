using System.ComponentModel.DataAnnotations;

namespace NTH.Controllers;

#region Request
public record UserLoginDTO([Length(2, 30)] string Username, [Length(5, 90)] string Password);

public record AccountCreationDTO([Required] long ID, [MinLength(14), MaxLength(300)] string Token, NewUserDTO NewUser);
#endregion Request

#region Response
#endregion Response
