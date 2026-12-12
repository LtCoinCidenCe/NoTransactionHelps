using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NTH.DBContext;

namespace NTH.Controllers;

[ApiController]
[Route("api/Ping")]
public class PingController(SQLiteContext database) : ControllerBase
{
	[HttpGet]
	public string Ping()
	{
		return "OK";
	}

	[HttpGet, Authorize]
	[Route("Authorized")]
	public string AuthorizedPing()
	{
		return "OK";
	}

	[HttpGet]
	[Route("Started")]
	public string HealthCheck()
	{
		if (!InitialHealthCheckWindow.IsCompleted)
		{
			database.ProgramStarts.Add(new());
			database.SaveChanges();
		}

		return "Healthy";
	}

	[HttpGet]
	[Route("Commit")]
	public string GetCommit()
	{
		return PipelineGitCommit.CurrentCommitHash;
	}

	private static readonly Task InitialHealthCheckWindow = Task.Delay(TimeSpan.FromSeconds(5));
}
