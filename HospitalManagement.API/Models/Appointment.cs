using HospitalManagement.API.Enums;
using HospitalManagement.API.Models.Identity;

namespace HospitalManagement.API.Models
{
    public class Appointment
    {
        public int Id {  get; set; }


        public DateTime Date { get; set; }//يوم الكشف
        public TimeSpan Time { get; set; }//الساعه

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

        public string? Notes {  get; set; }

        //fk
        public int? SecretaryId {  get; set; }
        public int DoctorId { get; set; }
        public int PatientId {  get; set; }

        //Navigation Propertis
        public Doctor Doctor { get; set; } = null!;
        public Patient Patient { get; set; } = null!;
        public Secretary? Secretary { get; set; }
    }




}

