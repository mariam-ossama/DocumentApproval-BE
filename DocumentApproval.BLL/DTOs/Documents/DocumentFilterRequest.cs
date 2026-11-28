using DocumentApproval.DAL.Data.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DocumentApproval.BLL.DTOs.Documents
{
    public sealed class DocumentFilterRequest
    {
        [MaxLength(250)]
        public string? Search { get; set; }
        [EnumDataType(typeof(DocumentStatus))]
        public DocumentStatus? Status { get; set; }
        [EnumDataType(typeof(Department))]
        public Department? Department { get; set; }
    }
}
