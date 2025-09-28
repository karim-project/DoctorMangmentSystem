using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoctorMangmentSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddDataToDoctor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into doctors (Name, Specialization, Phone, Email, MainImg) values ('Mollie Poile', 'Neurology', '591-200-6661', 'mpoile0@smugmug.com', '4.png');insert into doctors (Name, Specialization, Phone, Email, MainImg) values ('Demetria Bausmann', 'Neurology', '294-326-0366', 'dbausmann1@barnesandnoble.com', '5.png');insert into doctors (Name, Specialization, Phone, Email, MainImg) values ('Haleigh Ower', 'Dermatology', '626-232-6659', 'hower2@noaa.gov', '2.png');insert into doctors (Name, Specialization, Phone, Email, MainImg) values ('Adelice Pering', 'Cardiology', '773-169-5860', 'apering3@ca.gov', '2.png');insert into doctors (Name, Specialization, Phone, Email, MainImg) values ('Terry Scrowson', 'Pediatrics', '577-911-0997', 'tscrowson4@tripadvisor.com', '4.png');insert into doctors (Name, Specialization, Phone, Email, MainImg) values ('Merl Orgee', 'Dermatology', '198-121-7684', 'morgee5@mlb.com', '3.png');insert into doctors (Name, Specialization, Phone, Email, MainImg) values ('Mitchell Extill', 'Neurology', '246-538-3490', 'mextill6@cbsnews.com', '6.png');insert into doctors (Name, Specialization, Phone, Email, MainImg) values ('Shae Rimington', 'Cardiology', '890-848-7283', 'srimington7@live.com', '6.png');insert into doctors (Name, Specialization, Phone, Email, MainImg) values ('Joline Rugieri', 'Dermatology', '965-712-3126', 'jrugieri8@nbcnews.com', '5.png');insert into doctors (Name, Specialization, Phone, Email, MainImg) values ('Kasey Mucklow', 'Dermatology', '437-797-8673', 'kmucklow9@ihg.com', '2.png');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE doctors");
        }
    }
}
