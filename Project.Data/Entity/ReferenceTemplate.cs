using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;
using Project.Data.Enum;

namespace Project.Data.Entity
{
    public class ReferenceTemplate : EntityAuditBase<int>
    {
  
   
        [Required]
        [StringLength(255)]
        public string TemplateReferenceNumber { get; set; }

        [Required]
        public NumberingType NumberingType { get; set; }

        [Required]
        [StringLength(255)]
        public string ValueReferenceNumber { get; set; }
        // Foreign Keys
        public int TrackingBookId { get; set; }

        [ForeignKey("TrackingBookId")]
        public virtual TrackingBook TrackingBook { get; set; }


        public virtual ICollection<DocumentTrackingBook> DocumentTrackingBooks { get; set; } = new List<DocumentTrackingBook>();



        /*
        SQL INSERT mới cho ReferenceTemplate (không còn DocumentTrackingBookId):
        
        INSERT INTO ReferenceTemplate (
            TemplateReferenceNumber,
            NumberingType,
            CreatedDate,
            ModifiedDate,
            CreatedBy,
            ModifiedBy,
            IsDeleted
        ) VALUES (
            '[stt]/[nam]/[hinhthucvanban]-[donvi]',
            1, -- NumberingType.NumberingByRegister
            GETDATE(),
            GETDATE(),
            1, -- CreatedBy
            1, -- ModifiedBy
            0  -- IsDeleted
        );
        
        SQL INSERT cho DocumentTrackingBook với ReferenceTemplateId:
        
        INSERT INTO DocumentTrackingBook (
            DocumentId,
            TrackingBookId,
            ReferenceTemplateId,
            ValueReferenceNumber,
            CreatedDate,
            ModifiedDate,
            CreatedBy,
            ModifiedBy,
            IsDeleted
        ) VALUES (
            123, -- DocumentId
            1,   -- TrackingBookId
            1,   -- ReferenceTemplateId
            '5/2024/CVD-BTC', -- ValueReferenceNumber (đã được sinh)
            GETDATE(),
            GETDATE(),
            1,   -- CreatedBy
            1,   -- ModifiedBy
            0    -- IsDeleted
        );
        */
    }
}
