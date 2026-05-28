using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ShoesWPF.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Article { get; set;  }
        public string Title { get; set;  }

        public int UnitId { get; set; }
        public Unit? Unit { get; set; }
        public float? Price { get; set; }

        public int SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        public int ManufactureId { get; set; }
        public Manufacture? Manufacture { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public float CurrentDiscount { get; set; }
        public int Quantity { get; set; }
        public string? Description { get; set; }

        public string? PhotoPath { get; set; }

    }
}
