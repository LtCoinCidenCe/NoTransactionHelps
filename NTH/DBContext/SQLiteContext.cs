using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NTH.Models.Author;
using NTH.Models.CharacterReality;
using NTH.Models.DLPTask;
using NTH.Models.LiaoTian;
using NTH.Models.NTH;
using NTH.Models.User;
using NTH.Models.Video;
using NTH.Models.Work;
using NTH.Utilities;

namespace NTH.DBContext;

public class SQLiteContext : DbContext
{
	private readonly string NTHDBPath;

	public SQLiteContext(DbContextOptions<SQLiteContext> options, IConfiguration diConfiguration) : base(options)
	{
		string?[] candidates = [diConfiguration["NTHDBPath"], diConfiguration["NTHDataPath"]];
		foreach (var candidate in candidates)
		{
			if (!string.IsNullOrWhiteSpace(candidate))
			{
				NTHDBPath = candidate;
				return;
			}
		}
		throw new NTHException("NTHDataPath configuration is not provided");
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		optionsBuilder.UseSqlite($"Data Source={NTHDBPath}/NTHdatabase.db");
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		// no cascading by default, all foreign key prevents deletion
		foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
		{
			foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
		}
	}

	public async Task Flush(ILogger? logger)
	{
		var queryEnumerable = Database.SqlQueryRaw<WALCheckpointResult>("PRAGMA wal_checkpoint(TRUNCATE);").AsAsyncEnumerable();
		await foreach (var result in queryEnumerable)
		{
			if (logger is null)
				return;
			if (result is null)
			{
				logger.LogWarning("SQLite flush result is null");
				return;
			}
			logger.LogInformation("busy:{busy} log:{log} checkpointed:{checkpointed}", result.busy, result.log, result.checkpointed);
		}
	}

	public record WALCheckpointResult(int busy, int log, int checkpointed);

	public DbSet<ProgramStart> ProgramStarts { get; set; }

	public DbSet<UserID> Users { get; set; }
	public DbSet<UserIconHistory> UserIconHistories { get; set; }
	public DbSet<DisplaynameHistory> UserDisplaynameHistories { get; set; }
	public DbSet<UserRoleHistory> UserRoleHistories { get; set; }
	public DbSet<UserInvitationLink> UserInvitationLinks { get; set; }
	public DbSet<WorkContact> WorkContacts { get; set; }
	public DbSet<AuthorID> Authors { get; set; }
	public DbSet<AuthorIconHistory> AuthorIconHistories { get; set; }
	public DbSet<AuthorizationChangeHistory> AuthorizationChangeHistories { get; set; }
	public DbSet<AdditionalRequirementsHistory> AdditionalRequirementsHistories { get; set; }
	public DbSet<VideoID> Videos { get; set; }
	public DbSet<WorkID> Works { get; set; }

	public DbSet<DLPTaskID> DLPTasks { get; set; }

	public DbSet<Message> LiaoTianJiLu { get; set; }

	#region World Reality Information
	// 这边数据库希望只记录增加的项，已知的尽可能代码里写出
	public DbSet<CharacterID> CharacterReality { get; set; }
	//public DbSet<Province> ChinaProvinceReality { get; set; } // 这个比较稳定还是不需要了
	#endregion World Reality Information

	#region Supplementary Definition Reference Tables
	public DbSet<UserRoleSupplementary> UserRoleSupplementary { get; set; }
	public DbSet<WorkStatusSupplementary> WorkStatusSupplementary { get; set; }
	public DbSet<WorkTypeSupplementary> WorkTypeSupplementary { get; set; }
	public DbSet<DLPTaskStatusSupplementary> DLPTaskStatusSupplementary { get; set; }
	#endregion Supplementary Definition Reference Tables
}
