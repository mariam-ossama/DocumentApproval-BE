using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.DAL.Data.Entities.Enums
{
    public enum DocumentAction
    {
        Submitted = 1,
        Approved,
        Rejected,
        Resubmitted
    }
}
