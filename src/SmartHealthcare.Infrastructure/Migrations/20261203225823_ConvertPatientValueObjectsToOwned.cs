using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ConvertPatientValueObjectsToOwned : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.DoctorSchedules', 'EffectiveFromUtc') IS NULL
BEGIN
    ALTER TABLE [dbo].[DoctorSchedules] ADD [EffectiveFromUtc] datetime2 NOT NULL CONSTRAINT [DF_DoctorSchedules_EffectiveFromUtc] DEFAULT ('0001-01-01T00:00:00.0000000');
END
IF COL_LENGTH('dbo.DoctorSchedules', 'EffectiveToUtc') IS NULL
BEGIN
    ALTER TABLE [dbo].[DoctorSchedules] ADD [EffectiveToUtc] datetime2 NULL;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.DoctorSchedules', 'EffectiveToUtc') IS NOT NULL
BEGIN
    ALTER TABLE [dbo].[DoctorSchedules] DROP COLUMN [EffectiveToUtc];
END
IF COL_LENGTH('dbo.DoctorSchedules', 'EffectiveFromUtc') IS NOT NULL
BEGIN
    DECLARE @ConstraintName nvarchar(200);
    SELECT @ConstraintName = dc.name
    FROM sys.default_constraints dc
    INNER JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
    WHERE dc.parent_object_id = OBJECT_ID('dbo.DoctorSchedules') AND c.name = 'EffectiveFromUtc';
    IF @ConstraintName IS NOT NULL EXEC('ALTER TABLE [dbo].[DoctorSchedules] DROP CONSTRAINT [' + @ConstraintName + ']');
    ALTER TABLE [dbo].[DoctorSchedules] DROP COLUMN [EffectiveFromUtc];
END");
        }
    }
}
