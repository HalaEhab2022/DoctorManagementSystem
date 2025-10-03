using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoctorManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddDataToDoctorModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into Doctors (Name, Age, Description, Address, Salary, SpecializationId, Img) values ('Dr. Ahmed Wael', 43, 'Proin eu mi. Nulla ac enim. In tempor, turpis nec euismod scelerisque, quam turpis adipiscing lorem, vitae mattis nibh ligula nec sem. Duis aliquam convallis nunc. Proin at turpis a pede posuere nonummy. Integer non velit. Donec diam neque, vestibulum eget, vulputate ut, ultrices vel, augue. Vestibulum ante ipsum primis in faucibus orci luctus et ultrices posuere cubilia Curae; Donec pharetra, magna vestibulum aliquet ultrices, erat tortor sollicitudin mi, sit amet lobortis sapien sapien non mi. Integer ac neque.', '6166 Independence Way', 21320, 3, 'doctor1');insert into Doctors (Name, Age, Description, Address, Salary, SpecializationId, Img) values ('Dr. Kareem Ragab', 51, 'Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Proin interdum mauris non ligula pellentesque ultrices. Phasellus id sapien in sapien iaculis congue. Vivamus metus arcu, adipiscing molestie, hendrerit at, vulputate vitae, nisl. Aenean lectus. Pellentesque eget nunc. Donec quis orci eget orci vehicula condimentum.', '9553 Grover Lane', 23432, 1, 'doctor2');insert into Doctors (Name, Age, Description, Address, Salary, SpecializationId, Img) values ('Dr. Tamer Mahmoud', 55, 'Quisque porta volutpat erat. Quisque erat eros, viverra eget, congue eget, semper rutrum, nulla. Nunc purus. Phasellus in felis. Donec semper sapien a libero. Nam dui. Proin leo odio, porttitor id, consequat in, consequat ut, nulla. Sed accumsan felis.', '8681 Linden Avenue', 32779, 3, 'doctor3');insert into Doctors (Name, Age, Description, Address, Salary, SpecializationId, Img) values ('Dr. Mohamed Youssef', 53, 'Duis bibendum. Morbi non quam nec dui luctus rutrum. Nulla tellus. In sagittis dui vel nisl. Duis ac nibh. Fusce lacus purus, aliquet at, feugiat non, pretium quis, lectus. Suspendisse potenti. In eleifend quam a odio. In hac habitasse platea dictumst. Maecenas ut massa quis augue luctus tincidunt.', '3 Bellgrove Terrace', 27729, 2, 'doctor4');insert into Doctors (Name, Age, Description, Address, Salary, SpecializationId, Img) values ('Dr. Peter Mickel', 37, 'Maecenas tincidunt lacus at velit. Vivamus vel nulla eget eros elementum pellentesque. Quisque porta volutpat erat. Quisque erat eros, viverra eget, congue eget, semper rutrum, nulla. Nunc purus. Phasellus in felis. Donec semper sapien a libero. Nam dui.', '997 Fairfield Pass', 31025, 2, 'doctor5');insert into Doctors (Name, Age, Description, Address, Salary, SpecializationId, Img) values ('Dr. Eyad Khaled', 64, 'Nulla tellus. In sagittis dui vel nisl.', '0 Meadow Ridge Center', 33904, 3, 'doctor6');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Doctors");

        }
    }
}
