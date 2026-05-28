export interface TaskDto {
  taskId: number;
  title: string;
  status: string;
  priority: string;
}

export interface TaskResponse {
  tasks: TaskDto[];
  serverTimeMs: number;
}