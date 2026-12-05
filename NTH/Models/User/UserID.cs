using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using NTH.Models.Work;

namespace NTH.Models.User;

[Index(nameof(Username))]
public partial class UserID
{
	public long ID { get; set; }
	public long ByUserAudit { get; set; }
	// [Length(2, 30)] this doesn't work for DB
	[MaxLength(30)]
	public required string Username { get; set; }

	#region Profile Icon
	public Guid UserIconID { get; set; }
	public List<UserIconHistory> UserIconHistory { get; set; } = new();
	public DateTimeOffset IconChangeDate { get; set; } = DateTimeOffset.UtcNow;
	#endregion Profile Icon

	#region Display name
	// [Length(2, 30)] this doesn't work for DB
	[MaxLength(30)]
	public required string Displayname { get; set; }
	public List<DisplaynameHistory> DisplaynameHistory { get; set; } = new();
	public DateTimeOffset DisplaynameChangeDate { get; set; } = DateTimeOffset.UtcNow;
	#endregion Display name

	#region TitleWords
	[MaxLength(250)]
	public string TitleWords { get; set; } = string.Empty;
	public DateTimeOffset TitleWordsChangeDate { get; set; } = DateTimeOffset.UtcNow;
	#endregion TitleWords

	#region Password
	[MaxLength(99)]
	public required string Password { get; set; }
	public DateTimeOffset PasswordChangeDate { get; set; } = DateTimeOffset.UtcNow;
	#endregion Password

	#region User Roles
	public UserRole UserRole { get; set; }
	public List<UserRoleHistory> UserRoleHistory { get; set; } = new();
	public DateTimeOffset UserRoleChangeDate { get; set; } = DateTimeOffset.UtcNow;
	#endregion User Roles

	#region AllWorks
	public List<WorkContact> Contact { get; set; } = new();
	public List<WorkID> Works { get; set; } = new();
	#endregion AllWorks

	public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.UtcNow;
	public bool IsDeleted { get; set; } = false;
}
