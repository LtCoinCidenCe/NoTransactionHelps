using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NTH.Controllers;
using NTH.DBContext;
using NTH.Models.User;

namespace NTH.Services;

internal record LoginResult(long ID, UserRole Role, string DisplayName, PasswordVerificationResult Result);

public class UserService(SQLiteContext database)
{
	internal LoginResult Login(UserLoginDTO userLoginDTO)
	{
		UserID? user = database.Users.AsNoTracking().Where(x => x.Username == userLoginDTO.Username && !x.IsDeleted).FirstOrDefault();
		if (user is null)
			return new LoginResult(0, UserRole.User, "", PasswordVerificationResult.Failed);
		var result = passwordHasher.VerifyHashedPassword(userLoginDTO, user.Password, userLoginDTO.Password);
		return new LoginResult(user.ID, user.UserRole, user.Displayname, result);
	}

	/// <param name="ID">can be number or username</param>
	public UserID? GetUserByID(string ID)
	{
		System.Linq.Expressions.Expression<Func<UserID, bool>> predicate = x => x.Username == ID && !x.IsDeleted;
		if (long.TryParse(ID, out var numID))
			predicate = x => x.ID == numID && !x.IsDeleted;
		return database.Users.AsNoTracking().AsSplitQuery()
				.Include(x => x.DisplaynameHistory)
				.Include(x => x.UserRoleHistory)
				.FirstOrDefault(predicate);
	}

	/// <returns><b>null</b> if the user is not found. Else the new Display name history object</returns>
	public DisplaynameHistory? SetDisplayName(long ID, string newDisplayName, DateTimeOffset? dateTime)
	{
		UserID? user = database.Users.FirstOrDefault(x => x.ID == ID && !x.IsDeleted);
		if (user is null)
			return null;
		DateTimeOffset transactionTime = dateTime.GetValueOrDefault(DateTimeOffset.UtcNow);

		DisplaynameHistory newHistory = new() { Displayname = newDisplayName, CreationDate = transactionTime, User = user };
		database.UserDisplaynameHistories.Add(newHistory);

		user.Displayname = newDisplayName;
		user.DisplaynameChangeDate = transactionTime;
		database.SaveChanges();
		return newHistory;
	}

	/// <returns>updated rows</returns>
	public int SetTitleWords(long ID, string newTitleWords)
	{
		var now = DateTimeOffset.UtcNow;
		int updated = database.Users
			.Where(user => user.ID == ID && !user.IsDeleted)
			.ExecuteUpdate(setter => setter
				.SetProperty(user => user.TitleWords, newTitleWords)
				.SetProperty(user => user.TitleWordsChangeDate, now));
		return updated;
	}

	/// <returns>updated rows</returns>
	public int SetPassword(long ID, string password)
	{
		var hash = passwordHasher.HashPassword(nullUser, password);

		var now = DateTimeOffset.UtcNow;
		int updated = database.Users
			.Where(user => user.ID == ID)
			.ExecuteUpdate(setter => setter
				.SetProperty(user => user.Password, hash)
				.SetProperty(user => user.PasswordChangeDate, now));
		return updated;
	}

	/// <returns><b>null</b> if the user is not found. Else the new User Role History object</returns>
	public UserRoleHistory? SetUserRole(long ID, UserRole newRole)
	{
		UserID? user = database.Users.FirstOrDefault(user => user.ID == ID && !user.IsDeleted);
		if (user is null)
			return null;
		var dateTime = DateTimeOffset.UtcNow;

		UserRoleHistory newRow = new() { UserID = ID, UserRole = newRole, CreationDate = dateTime };
		database.UserRoleHistories.Add(newRow);

		user.UserRole = newRole;
		user.UserRoleChangeDate = dateTime;

		database.SaveChanges();
		return newRow;
	}

	/// <returns><b>null</b> if the username is already taken. Else the new created UserID</returns>
	public UserID? CreateNewUser(NewUserDTO newUser)
	{
		UserID userID = new()
		{
			Username = newUser.Username,
			Displayname = newUser.Displayname,
			Password = passwordHasher.HashPassword(nullUser, newUser.Password)
		};
		try
		{
			usernameTraffic.Wait();

			var existingUsername = database.Users
				.Where(x => x.Username == newUser.Username && !x.IsDeleted)
				.Select(x => new { x.ID, x.Username })
				.FirstOrDefault();
			if (existingUsername is not null)
				return null;
			database.Users.Add(userID);
			database.SaveChanges();
		}
		finally
		{
			usernameTraffic.Release();
		}

		userID.DisplaynameHistory.Add(new()
		{
			Displayname = userID.Displayname,
			CreationDate = userID.CreationDate,
		});
		userID.UserRoleHistory.Add(new()
		{
			UserRole = UserRole.User,
			CreationDate = userID.CreationDate
		});
		database.SaveChanges();
		return userID;
	}

	public static readonly UserLoginDTO nullUser = new(Username: "", Password: "");
	private static readonly PasswordHasher<UserLoginDTO> passwordHasher = new();
	public static SemaphoreSlim usernameTraffic = new(1, 1);
}
