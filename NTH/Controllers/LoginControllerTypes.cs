using System.ComponentModel.DataAnnotations;

namespace NTH.Controllers;

#region Request
public record UserLoginDTO([Length(2, 30)] string Username, [Length(5, 90)] string Password);
public record AccountCreationTestDTO(long ID, [MinLength(14), MaxLength(300)] string Token);
public record AccountCreationDTO(long ID, [MinLength(14), MaxLength(300)] string Token, NewUserDTO NewUser) : AccountCreationTestDTO(ID, Token);
#endregion Request

#region Response
public class InvitationToken
{
	public long ByUserAudit { get; set; }
	public DateTimeOffset CreationDate { get; set; }
	public int ConfidentNumber { get; set; } = Random.Shared.Next();
}
#endregion Response
