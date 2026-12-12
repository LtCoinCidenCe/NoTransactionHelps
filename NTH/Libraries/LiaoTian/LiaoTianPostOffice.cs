using System.Threading.Channels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using NTH.DBContext;
using NTH.Models.LiaoTian;
using NTH.SignalRHubs;
using NTH.Utilities;

namespace NTH.Libraries.LiaoTian;

public class LiaoTianPostOffice
{
	private readonly IServiceScopeFactory scopeFactory;
	private readonly Channel<MessageProcess> processingQ = Channel.CreateUnbounded<MessageProcess>();
	private readonly Task worker;
	private readonly IHubContext<LiaoTianHub> liaotianHub;
	/// <summary>
	/// The object would be added to service provider as a singleton so the scopefactory is used to create db units
	/// </summary>
	public LiaoTianPostOffice(IServiceScopeFactory diScopeFactory, [FromServices] IHubContext<LiaoTianHub> diLiaotianHub)
	{
		scopeFactory = diScopeFactory;
		liaotianHub = diLiaotianHub;
		worker = Task.Run(ProcessingRequest);
	}

	public async Task EnqueueAsync(MessageProcess message) => await processingQ.Writer.WriteAsync(message);

	private async Task ProcessingRequest()
	{
		using var s = scopeFactory.CreateScope();
		var db = s.ServiceProvider.GetService<SQLiteContext>() ?? throw new NTHException("Why this scope db could be empty");
		await foreach (MessageProcess msg in processingQ.Reader.ReadAllAsync())
		{
			var newDBmessage = new Message { UserID = msg.UserID, Words = msg.Words };
			db.LiaoTianJiLu.Add(newDBmessage);
			db.SaveChanges();
			await liaotianHub.Clients.All.SendAsync("newest", newDBmessage);
		}
	}
}
