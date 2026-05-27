using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.DTOs
{
    public class TaskResponseDto
    {
        public List<TaskDto> Tasks { get; set; }
        public long ServerTimeMs { get; set; }
    }
}
