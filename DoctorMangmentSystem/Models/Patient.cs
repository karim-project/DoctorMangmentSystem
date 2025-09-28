namespace DoctorMangmentSystem.Models
{
    public class Patient
    {
        public int Id { get; set; }  // PK
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Navigation
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }

}
