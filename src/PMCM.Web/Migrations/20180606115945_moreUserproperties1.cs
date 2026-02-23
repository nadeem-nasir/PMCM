using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;

namespace PMCM.Web.Migrations
{
    public partial class moreUserproperties1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
              name: "JobTitle",
              table: "AspNetUsers",
              nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Configuration",
                table: "AspNetUsers",
                nullable: true);

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
