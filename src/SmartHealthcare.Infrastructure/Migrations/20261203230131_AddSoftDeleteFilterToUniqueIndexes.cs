using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHealthcare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftDeleteFilterToUniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Patients_NationalCode",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_DoctorTimeOffs_DoctorId_DateUtc",
                table: "DoctorTimeOffs");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_MedicalLicenseNumber",
                table: "Doctors");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_NationalCode",
                table: "Patients",
                column: "NationalCode",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorTimeOffs_DoctorId_DateUtc",
                table: "DoctorTimeOffs",
                columns: new[] { "DoctorId", "DateUtc" },
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_MedicalLicenseNumber",
                table: "Doctors",
                column: "MedicalLicenseNumber",
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Patients_NationalCode",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_DoctorTimeOffs_DoctorId_DateUtc",
                table: "DoctorTimeOffs");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_MedicalLicenseNumber",
                table: "Doctors");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_NationalCode",
                table: "Patients",
                column: "NationalCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DoctorTimeOffs_DoctorId_DateUtc",
                table: "DoctorTimeOffs",
                columns: new[] { "DoctorId", "DateUtc" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_MedicalLicenseNumber",
                table: "Doctors",
                column: "MedicalLicenseNumber",
                unique: true);
        }
    }
}
