using System.ComponentModel.DataAnnotations;
using NTH.Models.LiaoTian;

namespace NTH.Controllers;

public struct NewMessageDTO
{
	[MaxLength(Message.MaxLength)]
	public required string Words { get; set; }
}
