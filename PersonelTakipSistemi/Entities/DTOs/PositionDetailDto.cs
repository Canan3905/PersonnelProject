using Core.Entities;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    public class PositionDetailDto : IDto
    {
        public int PositionId { get; set; }
        public int DepartmentId { get; set; }
        public string BranchName { get; set; }
        public string DepartmentName { get; set; }
        public string PositionName { get; set; }

    }
}
