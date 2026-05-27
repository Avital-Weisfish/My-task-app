using Repositories.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DTOs;

namespace Services.Mappings
{
    public static class TaskMapper
    {
        // פונקציה סטטית פשוטה שמקבלת Entity ומחזירה DTO
        public static TaskDto ToDto(TaskEntity entity)
        {
            return new TaskDto
            {
                TaskID = entity.TaskID,
                Title = entity.Title,
                Status = entity.Status
            };
        }
    }
}
