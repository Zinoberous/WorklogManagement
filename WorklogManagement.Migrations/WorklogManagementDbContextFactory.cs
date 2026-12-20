using WorklogManagement.Data;
using WorklogManagement.Migrations.Core;

namespace WorklogManagement.Migrations;

public sealed class WorklogManagementDbContextFactory() : BaseDesignTimeDbContextFactory<WorklogManagementDbContext>(connectionName: "WorklogManagement");
