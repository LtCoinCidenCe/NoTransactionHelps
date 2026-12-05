using System.ComponentModel.DataAnnotations;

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
	List<long>? Videos,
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
	List<long>? Videos,
	DateTimeOffset UpdatedAt,
	DateTimeOffset CreationDate,
	long Contact
) :
	AuthorResponse(ID, ByUserAudit, Name, AuthorIconID, IconChangeDate, YoutubeHomePage,
	NiconicoID, NiconicoHomePage, BilibiliHomePage,	TwitterHomePage, AuthorizedPerVideo,
	AllVideoAuthorized, AuthorizationChangeDate,	AdditionalRequirements, AdditionalRequirementsChangeDate,
	Videos, UpdatedAt, CreationDate);
#endregion Response
