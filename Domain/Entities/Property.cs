using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Common;

namespace Domain.Entities
{
    public class Property : BaseEntity
    {
        public Guid BusinessId { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public decimal PricePerNight { get; set; }

        public int Capacity { get; set; }

        public string City { get; set; } = null!;

        public string Address { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public Business Business { get; set; } = null!;

        public ICollection<PropertyImage> Images { get; set; }
            = new List<PropertyImage>();

        // public ICollection<PropertyAmenity> PropertyAmenities { get; set; }
        //     = new List<PropertyAmenity>();

        // public ICollection<Reservation> Reservations { get; set; }
        //     = new List<Reservation>();

        // public ICollection<AvailabilityBlock> AvailabilityBlocks { get; set; }
        //     = new List<AvailabilityBlock>();
    }
}