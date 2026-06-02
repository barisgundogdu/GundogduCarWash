using System.ComponentModel.DataAnnotations;

namespace GundogduCarWash.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zorunludur.")]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Araç tipi zorunludur.")]
        [StringLength(50)]
        public string VehicleType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hizmet tipi zorunludur.")]
        [StringLength(100)]
        public string ServiceType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Randevu tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "Randevu saati zorunludur.")]
        [StringLength(10)]
        public string AppointmentTime { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Note { get; set; }

        [StringLength(30)]
        public string Status { get; set; } = "Bekliyor";

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}