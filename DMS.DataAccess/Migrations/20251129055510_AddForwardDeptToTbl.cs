using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMS.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddForwardDeptToTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.CreateTable(
                name: "ForwardDepartments",
                columns: table => new
                {
                    ForwardId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InwardID = table.Column<int>(type: "int", nullable: false),
                    InwardNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentID = table.Column<int>(type: "int", nullable: false),
                    MemberID = table.Column<int>(type: "int", nullable: false),
                    ForwardedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ForwardedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ForwardedDocs = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ForwardDepartments", x => x.ForwardId);
                    table.ForeignKey(
                        name: "FK_ForwardDepartments_DepartmentMasters_DepartmentID",
                        column: x => x.DepartmentID,
                        principalTable: "DepartmentMasters",
                        principalColumn: "DepartmentID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ForwardDepartments_DepartmentMemberMaster_MemberID",
                        column: x => x.MemberID,
                        principalTable: "DepartmentMemberMaster",
                        principalColumn: "MemberId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ForwardDepartments_InwardMaster_InwardID",
                        column: x => x.InwardID,
                        principalTable: "InwardMaster",
                        principalColumn: "InwardID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ForwardDepartments_DepartmentID",
                table: "ForwardDepartments",
                column: "DepartmentID");

            migrationBuilder.CreateIndex(
                name: "IX_ForwardDepartments_InwardID",
                table: "ForwardDepartments",
                column: "InwardID");

            migrationBuilder.CreateIndex(
                name: "IX_ForwardDepartments_MemberID",
                table: "ForwardDepartments",
                column: "MemberID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ForwardDepartments");
        }
    }
}
