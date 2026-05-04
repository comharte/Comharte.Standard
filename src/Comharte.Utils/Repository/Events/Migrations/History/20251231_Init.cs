#nullable disable

namespace Comharte.Utils.Repository.Events.Migrations.History
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EventOutbox",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcessId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProcessStatusRef = table.Column<byte>(type: "tinyint", nullable: false),
                    ProcessFailures = table.Column<int>(type: "int", nullable: false),
                    ProcessDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CorrelationId = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Metadata = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    Payload = table.Column<byte[]>(type: "varbinary(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventOutbox", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventOutboxFailure",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OutboxId = table.Column<long>(type: "bigint", nullable: false),
                    PathDetails = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventOutboxFailure", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventOutbox_ProcessId_ProcessStatusRef",
                table: "EventOutbox",
                columns: new[] { "ProcessId", "ProcessStatusRef" });

            migrationBuilder.CreateIndex(
                name: "IX_EventOutboxFailure_OutboxId",
                table: "EventOutboxFailure",
                column: "OutboxId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventOutbox");

            migrationBuilder.DropTable(
                name: "EventOutboxFailure");
        }
    }
}
