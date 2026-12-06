using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using NTH.Models.Author;
using NTH.Models.Work;

namespace NTH.Controllers;

#region Request
public record NewAuthorDTO(
	[MaxLength(30)] string Name,
	[MaxLength(200)] string YoutubeHomePage = "",
	long NiconicoHomePage = 0,
	[MaxLength(200)] string BilibiliHomePage = "",
	[MaxLength(200)] string TwitterHomePage = "",
	bool AuthorizedPerVideo = false,
	bool AllVideoAuthorized = false,
	[MaxLength(800)] string TensaiRequirement = ""
);
public record AuthorizationChangeDTO(bool AuthorizedPerVideo, bool AllVideoAuthorized);
#endregion Request

#region Response
public record AuthorResponse(
	long ID,
	long ByUserAudit,
	string Name,
	Guid AuthorIconID,
	DateTimeOffset IconChangeDate,
	string YoutubeHomePage,
	long NiconicoID,
	string NiconicoHomePage,
	string BilibiliHomePage,
	string TwitterHomePage,
	bool AuthorizedPerVideo,
	bool AllVideoAuthorized,
	DateTimeOffset AuthorizationChangeDate,
	string AdditionalRequirements,
	DateTimeOffset AdditionalRequirementsChangeDate,
	ImmutableArray<long>? Videos,
	DateTimeOffset UpdatedAt,
	DateTimeOffset CreationDate
);

// plus long contact
public record AuthorWithContact(
	long ID,
	long ByUserAudit,
	string Name,
	Guid AuthorIconID,
	DateTimeOffset IconChangeDate,
	string YoutubeHomePage,
	long NiconicoID,
	string NiconicoHomePage,
	string BilibiliHomePage,
	string TwitterHomePage,
	bool AuthorizedPerVideo,
	bool AllVideoAuthorized,
	DateTimeOffset AuthorizationChangeDate,
	string AdditionalRequirements,
	DateTimeOffset AdditionalRequirementsChangeDate,
	ImmutableArray<long>? Videos,
	DateTimeOffset UpdatedAt,
	DateTimeOffset CreationDate,
	long Contact
) :
	AuthorResponse(ID, ByUserAudit, Name, AuthorIconID, IconChangeDate, YoutubeHomePage,
	NiconicoID, NiconicoHomePage, BilibiliHomePage,	TwitterHomePage, AuthorizedPerVideo,
	AllVideoAuthorized, AuthorizationChangeDate,	AdditionalRequirements, AdditionalRequirementsChangeDate,
	Videos, UpdatedAt, CreationDate);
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
#endregion
