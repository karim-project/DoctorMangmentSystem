namespace DoctorMangmentSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }  // PK
        public DateTime Date { get; set; }
        public string Status { get; set; }
       
        // FK
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;
    }
}
