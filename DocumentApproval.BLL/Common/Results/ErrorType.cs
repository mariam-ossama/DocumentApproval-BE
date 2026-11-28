using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.Common.Results
{
    public enum ErrorType
    {
        None,
        Validation,
        Unauthorized,
        Forbidden,
        NotFound,
        Conflict,
        Failure
    }
}
