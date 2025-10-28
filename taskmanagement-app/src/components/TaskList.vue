<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useTasks } from '@/composables/useTasks'
import type { TaskItem, CreateTaskRequest } from '@/types/task'
import TaskForm from './TaskForm.vue'
import TaskItemComponent from './TaskItem.vue'

const { fetchTasks, createTask, toggleTask } = useTasks()

const tasks = ref<TaskItem[]>([])
const loading = ref(false)
const error = ref<string | null>(null)

const loadTasks = async () => {
  loading.value = true
  error.value = null
  
  try {
    tasks.value = await fetchTasks()
  } catch (err) {
    error.value = 'Failed to load tasks. Please try again.'
    console.error(err)
  } finally {
    loading.value = false
  }
}

const handleCreateTask = async (data: CreateTaskRequest) => {
  try {
    await createTask(data)
    await loadTasks()
  } catch (err) {
    error.value = 'Failed to create task. Please try again.'
    console.error(err)
  }
}

const handleToggleTask = async (id: string) => {
  try {
    await toggleTask(id)
    await loadTasks()
  } catch (err) {
    error.value = 'Failed to toggle task. Please try again.'
    console.error(err)
  }
}

onMounted(() => {
  loadTasks()
})
</script>

<template>
  <div class="task-list-container">
    <header class="header">
      <h1>Task Management</h1>
    </header>

    <TaskForm @create="handleCreateTask" />

    <div v-if="error" class="error-message">
      {{ error }}
    </div>

    <div v-if="loading" class="loading">Loading tasks...</div>

    <div v-else-if="tasks.length === 0" class="empty-state">
      No tasks yet. Create your first task above!
    </div>

    <div v-else class="tasks-grid">
      <TaskItemComponent
        v-for="task in tasks"
        :key="task.id"
        :task="task"
        @toggle="handleToggleTask"
      />
    </div>
  </div>
</template>

<style scoped>
.task-list-container {
  max-width: 800px;
  margin: 0 auto;
  padding: 40px 20px;
}

.header {
  margin-bottom: 32px;
}

.header h1 {
  margin: 0;
  font-size: 32px;
  color: #333;
  text-align: center;
}

.error-message {
  background: #ffebee;
  color: #c62828;
  padding: 12px 16px;
  border-radius: 4px;
  margin-bottom: 16px;
  text-align: center;
}

.loading {
  text-align: center;
  padding: 40px;
  color: #666;
  font-size: 16px;
}

.empty-state {
  text-align: center;
  padding: 60px 20px;
  color: #999;
  font-size: 16px;
}

.tasks-grid {
  display: flex;
  flex-direction: column;
  gap: 16px;
}
</style>
