using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MvcApplication.Migrations.DataBase
{
    /// <inheritdoc />
    public partial class DataBaseMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Branch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    tempTotalCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branch", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BranchDetail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BranchId = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    PurchasePrice = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    SellingPrice = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    AvailableQty = table.Column<int>(type: "int", nullable: false),
                    SoldQty = table.Column<int>(type: "int", nullable: false),
                    tempTotalCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BranchDetail_Branch_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BranchDetail_BranchId",
                table: "BranchDetail",
                column: "BranchId");
            migrationBuilder.Sql("create  procedure [dbo].[GetAllBranches]\r\n@Name Nvarchar(100)='',@Code Nvarchar(100)='',@PageIndex int,@PageSize int\r\n\tas \r\nset NoCount ON\r\nDeclare @Query AS NVarchar(4000)\r\nDeclare @ParamDefinition as NVarchar(2000)\r\n\r\nBEGIN\r\n\r\n\r\n\r\n\t SELECT( select count(*)  AS tempTotalCount  from Branch\r\nwhere(IsDeleted=0 and ( Name Like('%'+@Name+'%') and Code Like ('%'+@Code+'%')))\r\n) as tempTotalCount,\r\nId,Name,Code,IsDeleted \r\n\t from Branch\r\n\twhere(IsDeleted=0 and ( Name Like('%'+@Name+'%') and Code Like ('%'+@Code+'%')))\r\n\torder by id desc Offset @Pagesize*(@Pageindex-1) Rows Fetch next @Pagesize rows only\r\n\r\nEND");
            migrationBuilder.Sql("create procedure [dbo].[GetAllBranchDetailsByBranchId]\r\n@BranchId int,@Name Nvarchar(100)='',@Code Nvarchar(100)='',@PageIndex int,@PageSize int\r\n\tas \r\nset NoCount ON\r\nDeclare @Query AS NVarchar(4000)\r\nDeclare @ParamDefinition as NVarchar(2000)\r\n\r\nBEGIN\r\n\r\n\r\n\r\n\t SELECT( select count(*)  AS tempTotalCount  from BranchDetail\r\nwhere(IsDeleted=0 and BranchId=@BranchId and ( ProductName Like('%'+@Name+'%') and ProductCode Like ('%'+@Code+'%')))\r\n) as tempTotalCount,\r\nId,ProductName,ProductCode,IsDeleted ,BranchId,PurchasePrice,SellingPrice,AvailableQty,SoldQty\r\n\t from BranchDetail\r\n\twhere(IsDeleted=0  and BranchId=@BranchId and ( ProductName Like('%'+@Name+'%') and ProductCode Like ('%'+@Code+'%')))\r\n\torder by id desc Offset @Pagesize*(@Pageindex-1) Rows Fetch next @Pagesize rows only\r\n\r\nEND");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BranchDetail");

            migrationBuilder.DropTable(
                name: "Branch");
            migrationBuilder.Sql("Delete proc [dbo].[GetAllBranches]");
            migrationBuilder.Sql("Delete proc [dbo].[GetAllBranchDetailsByBranchId]");
        }
    }
}
