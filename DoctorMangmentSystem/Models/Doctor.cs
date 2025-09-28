namespace DoctorMangmentSystem.Models
{
    public class Doctor
    {
        
            public int Id { get; set; }  // PK
            public string Name { get; set; } = string.Empty;
            public string Specialization { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;

           
            public string? MainImg { get; set; } = string.Empty;

            
            public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        

    }
}
