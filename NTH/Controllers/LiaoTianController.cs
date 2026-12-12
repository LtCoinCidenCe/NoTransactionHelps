using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NTH.Controllers.Filters;
using NTH.DBContext;
using NTH.Libraries.LiaoTian;
using NTH.Middlewares;
using NTH.Models.LiaoTian;
using System.ComponentModel.DataAnnotations;

namespace NTH.Controllers;

/// <summary>
/// 聊天记录按ID存预计顺序且连续无删除
/// </summary>
[Authorize, ApiController, Route("api/LiaoTian")]
public class LiaoTianController([FromServices] SQLiteContext database,
	[FromServices] RequestingUser requestingUser) : ControllerBase
{
	[HttpPost, Route("ShuoHua")]
	public async Task<string> NewMessage([FromServices] LiaoTianPostOffice office, [FromBody] NewMessageDTO newMessage)
	{
		await office.EnqueueAsync(new MessageProcess(requestingUser.UserID, newMessage.Words));
		return "OK";
	}

	/// <summary>
	/// 刚登录获取消息，如果太旧则直接看最新
	/// </summary>
	[HttpGet, Route("History")]
	public IQueryable<Message> GetChatHistory([FromQuery, Required] long lastReceivedChatID)
	{
		long? max = database.LiaoTianJiLu.Max(x => (long?)x.ID); // haha just convert to long? to avoid exception when table is empty
		if (lastReceivedChatID + 70 < max)
			return database.LiaoTianJiLu.Where(x => x.ID > lastReceivedChatID);
		// history too long return newest instead
		return database.LiaoTianJiLu.OrderByDescending(x => x.ID).Take(70);
	}

	/// <summary>
	/// 往前指定读70条
	/// </summary>s
	[HttpGet, Route("Take70")]
	public IQueryable<Message> Take70Message([FromQuery, Required] long oldestMsg)
	{
		var leftEnd = oldestMsg - 70;
		return database.LiaoTianJiLu.Where(x => x.ID >= leftEnd && x.ID < oldestMsg);
	}
}
