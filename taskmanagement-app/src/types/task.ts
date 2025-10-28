export interface TaskItem {
  id: string
  title: string
  description: string
  isDone: boolean
}

export interface CreateTaskRequest {
  title: string
  description: string
}
