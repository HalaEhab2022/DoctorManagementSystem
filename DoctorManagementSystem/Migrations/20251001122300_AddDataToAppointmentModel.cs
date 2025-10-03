using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoctorManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddDataToAppointmentModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into Appointments (PatientName, Date, Time, DoctorId) values ('Fredrick Mc Gaughey', '2021-12-19', '12:30 PM', 5);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Hillie Lankford', '2025-09-02', '8:56 AM', 6);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Asher Nanninini', '2025-04-16', '2:30 PM', 4);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Vivi Sweetenham', '2025-01-03', '12:07 PM', 2);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Fitzgerald Richardson', '2022-06-23', '4:16 PM', 2);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Annemarie Showen', '2023-09-13', '9:33 AM', 3);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Cordula Cornelleau', '2025-07-01', '1:53 PM', 2);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Laird Horlock', '2024-08-23', '1:33 PM', 4);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Washington Medwell', '2021-01-13', '10:54 AM', 2);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Conway Dyde', '2024-03-27', '4:47 PM', 1);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Caro Troy', '2023-11-27', '11:32 AM', 5);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Moises Ullyott', '2024-06-15', '11:32 AM', 4);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Tedie Barnwille', '2021-04-18', '10:32 AM', 4);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Anestassia Guyon', '2025-06-06', '4:16 PM', 6);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Nickey Rupp', '2022-07-07', '11:33 AM', 5);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Hy Crowson', '2024-01-18', '3:44 PM', 3);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Pearla Maddy', '2023-05-14', '1:26 PM', 2);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Ophelia Wooller', '2020-11-27', '12:50 PM', 5);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Shantee Thom', '2022-03-15', '8:42 AM', 6);insert into Appointments (PatientName, Date, Time, DoctorId) values ('Kaye Aberkirder', '2025-02-15', '11:23 AM', 5);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Appointments");
        }
    }
}
