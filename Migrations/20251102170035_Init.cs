using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalProjectAPI.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Specialization = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LicenseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ConsultationFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WorkingHours = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Doctors_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Patients_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Scheduled"),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.CheckConstraint("CK_Appointment_Status", "[Status] IN ('Scheduled', 'Completed', 'Cancelled')");
                    table.ForeignKey(
                        name: "FK_Appointments_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedicalRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    VisitDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Diagnosis = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Treatment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Prescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalRecords_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalRecords_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "1", "9d09ee78-2760-40a6-a1b2-c1636c8fffc1", "Admin", "ADMIN" },
                    { "2", "0edbf765-6a04-4d3d-ac81-7d41c29eaacc", "Doctor", "DOCTOR" },
                    { "3", "9dac5328-9020-4798-9e47-e9de88496938", "Patient", "PATIENT" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Address", "ConcurrencyStamp", "CreatedAt", "DateOfBirth", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UpdatedAt", "UserName" },
                values: new object[,]
                {
                    { "admin-user-id-001", 0, "Clinic Head Office", "f238b0b1-3abe-458e-8b4b-0a392c610090", new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), null, "admin@clinic.com", true, "System", "Male", "Administrator", false, null, "ADMIN@CLINIC.COM", "ADMIN", "AQAAAAIAAYagAAAAEGaXuMdaZzkVQRohZo2AANIZWFQeyESUN4FPhmeOimnTyhJwaGI4CfbgqOLmEu6+jw==", null, false, "43564519-cb16-41ae-8002-2b6468787bbc", false, null, "admin" },
                    { "doctor-user-id-001", 0, "Cairo, Egypt", "489d709e-3fd2-4b45-969b-c57db963672a", new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(1980, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "john.smith@clinic.com", true, "John", "Male", "Smith", false, null, "JOHN.SMITH@CLINIC.COM", "DR.JOHN", "AQAAAAIAAYagAAAAEF1dtWh1UgsnJ/u9IYc/rxhlz6etaSMDsaa2ez2xcicub3cTnxDm0blCxzIRKl3uxQ==", "+201234567891", true, "3c046cc3-5730-45f9-bc6f-ee597d512aa7", false, null, "dr.john" },
                    { "doctor-user-id-002", 0, "Alexandria, Egypt", "206dbd64-54a5-4fde-a867-f85ff46e9b0c", new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(1985, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "sarah.johnson@clinic.com", true, "Sarah", "Female", "Johnson", false, null, "SARAH.JOHNSON@CLINIC.COM", "DR.SARAH", "AQAAAAIAAYagAAAAEHBfYTM0BxrZR21EDx1Jaz79Wl4k3JF0VNcVbB1RX6kIk3fujltV04kst8sXjjhdTA==", "+201234567892", true, "182b1c0c-462e-4169-b7f4-f613a54b6986", false, null, "dr.sarah" },
                    { "doctor-user-id-003", 0, "Giza, Egypt", "80999b40-f5a7-4177-ab8d-06fe109f4271", new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(1978, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "michael.brown@clinic.com", true, "Michael", "Male", "Brown", false, null, "MICHAEL.BROWN@CLINIC.COM", "DR.MICHAEL", "AQAAAAIAAYagAAAAEAz0xU1VAK6fTENCdjvnQBj1JJdbSUUouVV52OQqNKWoevreFlRCLuLbOsIqJecIGw==", "+201234567893", true, "80808c01-0905-4457-b095-04c93d022e14", false, null, "dr.michael" },
                    { "patient-user-id-001", 0, "123 Main Street, Cairo, Egypt", "c3a84772-f6db-44d8-a711-d019c957cda6", new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(1985, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "robert.wilson@email.com", true, "Robert", "Male", "Wilson", false, null, "ROBERT.WILSON@EMAIL.COM", "ROBERT.WILSON", "AQAAAAIAAYagAAAAEL+b0pKA5a7Si+mAyfu3UNg1lBXeHAwdzSdJfR6+7OoV8EwC8GdfnIC4JyoEJgH1JQ==", "+201234567894", true, "087486b5-e209-4cfe-b11b-fa3e7c102840", false, null, "robert.wilson" },
                    { "patient-user-id-002", 0, "456 Oak Avenue, Alexandria, Egypt", "f14815de-ba5b-4ee0-95b7-d83d4b748c7f", new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(1990, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "emily.davis@email.com", true, "Emily", "Female", "Davis", false, null, "EMILY.DAVIS@EMAIL.COM", "EMILY.DAVIS", "AQAAAAIAAYagAAAAEFpv2boeRqH4q3b4cGSIyO02Aqdp1/vwJrASXRxhSyitfazMWyt9ZARB3buHYXddkA==", "+201234567895", true, "471934e5-5463-4318-84b4-f28796def0bd", false, null, "emily.davis" },
                    { "patient-user-id-003", 0, "789 Garden City, Giza, Egypt", "69cb974c-6972-48b8-a0c3-2b2f6a2cc5a4", new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(1988, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "mohamed.ahmed@email.com", true, "Mohamed", "Male", "Ahmed", false, null, "MOHAMED.AHMED@EMAIL.COM", "MOHAMED.AHMED", "AQAAAAIAAYagAAAAEIBADX09Z9T2Sy0JL+pJMiIf5ZxHNf/K1WmMAYEbBcES4/o4ZbmMT7/Pp/95wlL/hw==", "+201234567896", true, "2abaf629-6e03-4202-ae29-1fc13a4e0861", false, null, "mohamed.ahmed" }
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "ApplicationUserId", "ConsultationFee", "CreatedAt", "DeletedAt", "Email", "FirstName", "IsDeleted", "LastName", "LicenseNumber", "Phone", "Specialization", "UpdatedAt", "WorkingHours" },
                values: new object[] { 4, null, 220.00m, new DateTime(2025, 9, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(2025, 10, 23, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), "david.wilson@clinic.com", "David", true, "Wilson", "DOC004", "+201234567897", "Neurology", new DateTime(2025, 10, 23, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), "9:00 AM - 5:00 PM" });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "Address", "ApplicationUserId", "CreatedAt", "DateOfBirth", "DeletedAt", "Email", "FirstName", "Gender", "IsDeleted", "LastName", "Phone", "UpdatedAt" },
                values: new object[] { 4, "321 Palm Street, Luxor, Egypt", null, new DateTime(2025, 10, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(1992, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 10, 28, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), "anna.taylor@email.com", "Anna", "Female", true, "Taylor", "+201234567898", new DateTime(2025, 10, 28, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067) });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "1", "admin-user-id-001" },
                    { "2", "doctor-user-id-001" },
                    { "2", "doctor-user-id-002" },
                    { "2", "doctor-user-id-003" },
                    { "3", "patient-user-id-001" },
                    { "3", "patient-user-id-002" },
                    { "3", "patient-user-id-003" }
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "ApplicationUserId", "ConsultationFee", "CreatedAt", "DeletedAt", "Email", "FirstName", "IsDeleted", "LastName", "LicenseNumber", "Phone", "Specialization", "UpdatedAt", "WorkingHours" },
                values: new object[,]
                {
                    { 1, "doctor-user-id-001", 200.00m, new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), null, "john.smith@clinic.com", "John", false, "Smith", "DOC001", "+201234567891", "Cardiology", null, "9:00 AM - 5:00 PM" },
                    { 2, "doctor-user-id-002", 180.00m, new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), null, "sarah.johnson@clinic.com", "Sarah", false, "Johnson", "DOC002", "+201234567892", "Pediatrics", null, "10:00 AM - 6:00 PM" },
                    { 3, "doctor-user-id-003", 150.00m, new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), null, "michael.brown@clinic.com", "Michael", false, "Brown", "DOC003", "+201234567893", "Dermatology", null, "8:00 AM - 4:00 PM" }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "Address", "ApplicationUserId", "CreatedAt", "DateOfBirth", "DeletedAt", "Email", "FirstName", "Gender", "IsDeleted", "LastName", "Phone", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "123 Main Street, Cairo, Egypt", "patient-user-id-001", new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(1985, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "robert.wilson@email.com", "Robert", "Male", false, "Wilson", "+201234567894", null },
                    { 2, "456 Oak Avenue, Alexandria, Egypt", "patient-user-id-002", new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(1990, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "emily.davis@email.com", "Emily", "Female", false, "Davis", "+201234567895", null },
                    { 3, "789 Garden City, Giza, Egypt", "patient-user-id-003", new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(1988, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "mohamed.ahmed@email.com", "Mohamed", "Male", false, "Ahmed", "+201234567896", null }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "AppointmentDate", "CreatedAt", "DeletedAt", "DoctorId", "IsDeleted", "Notes", "PatientId", "Reason", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 4, 3, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), null, 1, false, "Patient has history of hypertension", 1, "Routine heart checkup and consultation", "Scheduled", null },
                    { 2, new DateTime(2025, 11, 5, 7, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), null, 2, false, null, 2, "Child vaccination and general checkup", "Scheduled", null },
                    { 3, new DateTime(2025, 11, 6, 4, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(2025, 10, 26, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), null, 3, false, "Prescribed antihistamine cream", 3, "Skin allergy treatment", "Completed", new DateTime(2025, 11, 1, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067) },
                    { 4, new DateTime(2025, 11, 1, 8, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(2025, 10, 23, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), new DateTime(2025, 10, 30, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), 2, true, "Will reschedule", 1, "Patient unavailable", "Cancelled", new DateTime(2025, 10, 30, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067) }
                });

            migrationBuilder.InsertData(
                table: "MedicalRecords",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Diagnosis", "DoctorId", "IsDeleted", "PatientId", "Prescription", "Treatment", "UpdatedAt", "VisitDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), null, "Stage 1 Hypertension", 1, false, 1, "Lisinopril 10mg once daily, Reduce salt intake, Regular exercise", "Prescribed antihypertensive medication and lifestyle modifications", null, new DateTime(2025, 10, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067) },
                    { 2, new DateTime(2025, 11, 2, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067), null, "Contact Dermatitis", 3, false, 3, "Hydrocortisone cream 1% twice daily, Cetirizine 10mg once daily", "Topical corticosteroid cream and oral antihistamines", null, new DateTime(2025, 11, 1, 17, 0, 31, 81, DateTimeKind.Utc).AddTicks(1067) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_AppointmentDate",
                table: "Appointments",
                column: "AppointmentDate");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_DoctorId_AppointmentDate",
                table: "Appointments",
                columns: new[] { "DoctorId", "AppointmentDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientId_AppointmentDate",
                table: "Appointments",
                columns: new[] { "PatientId", "AppointmentDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_Status",
                table: "Appointments",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_ApplicationUserId",
                table: "Doctors",
                column: "ApplicationUserId",
                unique: true,
                filter: "[ApplicationUserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_Email_IsDeleted",
                table: "Doctors",
                columns: new[] { "Email", "IsDeleted" },
                unique: true,
                filter: "IsDeleted = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_LicenseNumber_IsDeleted",
                table: "Doctors",
                columns: new[] { "LicenseNumber", "IsDeleted" },
                unique: true,
                filter: "IsDeleted = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_Phone_IsDeleted",
                table: "Doctors",
                columns: new[] { "Phone", "IsDeleted" },
                unique: true,
                filter: "IsDeleted = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecords_DoctorId",
                table: "MedicalRecords",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecords_PatientId",
                table: "MedicalRecords",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecords_VisitDate",
                table: "MedicalRecords",
                column: "VisitDate");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_ApplicationUserId",
                table: "Patients",
                column: "ApplicationUserId",
                unique: true,
                filter: "[ApplicationUserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_Email_IsDeleted",
                table: "Patients",
                columns: new[] { "Email", "IsDeleted" },
                unique: true,
                filter: "IsDeleted = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_FirstName_LastName",
                table: "Patients",
                columns: new[] { "FirstName", "LastName" });

            migrationBuilder.CreateIndex(
                name: "IX_Patients_Phone_IsDeleted",
                table: "Patients",
                columns: new[] { "Phone", "IsDeleted" },
                unique: true,
                filter: "IsDeleted = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "MedicalRecords");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Doctors");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "AspNetUsers");
        }
    }
}
