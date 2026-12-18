using WorklogManagement.Data;

namespace WorklogManagement.Migrations;

public sealed class WorklogManagementDbContextFactory() : BaseDesignTimeDbContextFactory<WorklogManagementDbContext>(connectionName: "WorklogManagement");
