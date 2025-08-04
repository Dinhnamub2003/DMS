using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;
using Project.Data.Enum;

namespace Project.Data.Entity
{
    public class ComponentReferenceTemplate : EntityAuditBase<int>
    {
        [Required]
        [StringLength(255)]
        public string Element { get; set; }

        [Required]
        [StringLength(25)]
        public string Acronym { get; set; }
    }
}
