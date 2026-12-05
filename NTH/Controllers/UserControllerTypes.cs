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
	public List<DisplaynameHistory>? DisplaynameHistory { get; set; }
	public DateTimeOffset DisplaynameChangeDate { get; set; }

	public string TitleWords { get; set; } = string.Empty;
	public DateTimeOffset TitleWordsChangeDate { get; set; }

	public UserRole UserRole { get; set; }
	public List<UserRoleHistory>? UserRoleHistory { get; set; }
	public DateTimeOffset UserRoleChangeDate { get; set; }

	public List<long>? Contact { get; set; }

	public DateTimeOffset CreationDate { get; set; }

	public static NonSensitiveUserDTO FromDBModel(UserID userID) => new NonSensitiveUserDTO()
	{
		ID = userID.ID,
		Username = userID.Username,
		UserIconID = userID.UserIconID,
		IconChangeDate = userID.IconChangeDate,
		Displayname = userID.Displayname,
		DisplaynameHistory = userID.DisplaynameHistory.Count > 0 ? userID.DisplaynameHistory : null,
		DisplaynameChangeDate = userID.DisplaynameChangeDate,
		TitleWords = userID.TitleWords,
		TitleWordsChangeDate = userID.TitleWordsChangeDate,
		UserRole = (UserRole)(int)userID.UserRole,
		UserRoleHistory = userID.UserRoleHistory.Count > 0 ? userID.UserRoleHistory : null,
		UserRoleChangeDate = userID.UserRoleChangeDate,
		Contact = userID.Contact.Count > 0 ? userID.Contact.Select(tact => tact.AuthorID).ToList() : null,
		CreationDate = userID.CreationDate
	};
}
#endregion Response

#region Transformations
public static class AuthorDTOExtensions
{
	/// <summary>
	/// be aware this returned object contains AdditionalRequirementsHistory and AuthorizationChangeHistory
	/// </summary>
	/// <returns></returns>
	public static AuthorID ToDBModel(this NewAuthorDTO newAuthorDTO)
	{
		var datetime = DateTimeOffset.UtcNow;
		var newAuthor = new AuthorID()
		{
			Name = newAuthorDTO.Name,
			YoutubeHomePage = newAuthorDTO.YoutubeHomePage,
			NiconicoID = newAuthorDTO.NiconicoHomePage,
			BilibiliHomePage = newAuthorDTO.BilibiliHomePage,
			TwitterHomePage = newAuthorDTO.TwitterHomePage,
			AuthorizedPerVideo = newAuthorDTO.AuthorizedPerVideo,
			AllVideoAuthorized = newAuthorDTO.AllVideoAuthorized,
			AuthorizationChangeDate = datetime,
			AdditionalRequirements = newAuthorDTO.TensaiRequirement,
			AdditionalRequirementsChangeDate = datetime,
			CreationDate = datetime
		};
		newAuthor.AdditionalRequirementsHistory.Add(new()
		{
			CreationDate = datetime,
			TensaiRequirements = newAuthorDTO.TensaiRequirement
		});
		newAuthor.AuthorizationChangeHistory.Add(new()
		{
			AuthorizedPerVideo = newAuthorDTO.AuthorizedPerVideo,
			AllVideoAuthorized = newAuthorDTO.AllVideoAuthorized,
			CreationDate = datetime
		});
		return newAuthor;
	}

	public static AuthorWithContact AuthorIDtoAuthorWithContact(AuthorID authorDB)
	{
		WorkContact? contact = authorDB.Contact.OrderByDescending(y => y.ID).FirstOrDefault();
		return new AuthorWithContact(
		authorDB.ID,
		authorDB.ByUserAudit,
		authorDB.Name,
		authorDB.AuthorIconID,
		authorDB.IconChangeDate,
		authorDB.YoutubeHomePage,
		authorDB.NiconicoID,
		authorDB.NiconicoHomePage,
		authorDB.BilibiliHomePage,
		authorDB.TwitterHomePage,
		authorDB.AuthorizedPerVideo,
		authorDB.AllVideoAuthorized,
		authorDB.AuthorizationChangeDate,
		authorDB.AdditionalRequirements,
		authorDB.AdditionalRequirementsChangeDate,
		null,
		authorDB.UpdatedAt,
		authorDB.CreationDate,
		contact is null ? 0 : contact.UserID
		);
	}
}
#endregion Transformations
