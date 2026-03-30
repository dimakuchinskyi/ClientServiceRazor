using System;
using System.ComponentModel.DataAnnotations;

namespace ClientServiceRazor.Features.Clients.ViewModels
{
    public class AddressViewModel
    {
        public Guid ClientId { get; set; }

        [Required]
        [StringLength(100)]
        public string? Country { get; set; }

        [Required]
        [StringLength(100)]
        public string? Region { get; set; }

        [StringLength(100)]
        public string? Area { get; set; }

        [Required]
        [StringLength(100)]
        public string? City { get; set; }

        [Required]
        [StringLength(150)]
        public string? Street { get; set; }

        [Required]
        [StringLength(20)]
        public string? Building { get; set; }

        [StringLength(20)]
        public string? Apartment { get; set; }

        [StringLength(10)]
        public string? Entrance { get; set; }

        [StringLength(20)]
        public string? Room { get; set; }
    }
}
