using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Text;

namespace EcommerceBusinessHub.Domain.Entities
{
    public class AppFiles : BaseEntity
    {
        public string FilePath { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public Guid EntityId { get; set; }

        public AppModule AppModule { get; set; }

        public FileType FileType { get; set; }
    }
}
