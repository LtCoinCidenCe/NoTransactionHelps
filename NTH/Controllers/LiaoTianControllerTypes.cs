using System.ComponentModel.DataAnnotations;
using NTH.Models.LiaoTian;

namespace NTH.Controllers;

#region Request
public struct NewMessageDTO
{
	[MaxLength(Message.MaxLength)]
	public required string Words { get; set; }
}
#endregion Request

#region Response
#endregion Response
