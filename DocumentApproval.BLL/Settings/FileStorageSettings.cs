using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.Settings
{
    public sealed class FileStorageSettings
    {
        public const string SectionName = "FileStorage";
        public string RootPath { get; set; } = "App_Data/Documents";
        public long MaxFileSizeBytes { get; set; } = 50 * 1024 * 1024;
    }
}
