using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using NTH.Models.Author;
using NTH.Models.User;
using NTH.Models.Work;

namespace NTH.Controllers;

#region Request
/// <summary>
/// Request
/// </summary>
public record NewUserDTO([Length(2, 30)] string Username, [Length(2, 30)] string Displayname, [Length(5, 90)] string Password);
#endregion Request

#region Response
/// <summary>
/// Response
/// </summary>
public record NonSensitiveUserDTO
{
	public NonSensitiveUserDTO()
	{
	}

	public long ID { get; set; }
	public required string Username { get; set; }
	public Guid UserIconID { get; set; }
	public DateTimeOffset IconChangeDate { get; set; }

	public required string Displayname { get; set; }
	public ImmutableArray<DisplaynameHistory>? DisplaynameHistory { get; set; }
	public DateTimeOffset DisplaynameChangeDate { get; set; }

	public string TitleWords { get; set; } = string.Empty;
	public DateTimeOffset TitleWordsChangeDate { get; set; }

	public UserRole UserRole { get; set; }
	public ImmutableArray<UserRoleHistory>? UserRoleHistory { get; set; }
	public DateTimeOffset UserRoleChangeDate { get; set; }

	public ImmutableArray<long>? Contact { get; set; }

	public DateTimeOffset CreationDate { get; set; }

	public static NonSensitiveUserDTO FromDBModel(UserID userID) => new NonSensitiveUserDTO()
	{
		ID = userID.ID,
		Username = userID.Username,
		UserIconID = userID.UserIconID,
		IconChangeDate = userID.IconChangeDate,
		Displayname = userID.Displayname,
		DisplaynameHistory = userID.DisplaynameHistory.Count > 0 ? [.. userID.DisplaynameHistory] : null,
		DisplaynameChangeDate = userID.DisplaynameChangeDate,
		TitleWords = userID.TitleWords,
		TitleWordsChangeDate = userID.TitleWordsChangeDate,
		UserRole = (UserRole)(int)userID.UserRole,
		UserRoleHistory = userID.UserRoleHistory.Count > 0 ? [.. userID.UserRoleHistory] : null,
		UserRoleChangeDate = userID.UserRoleChangeDate,
		Contact = userID.Contact.Count > 0 ? [.. userID.Contact.Select(tact => tact.AuthorID)] : null,
		CreationDate = userID.CreationDate
	};
}
#endregion Response

#region Transformations
#endregion Transformations
