<script setup lang="ts">
import { ref } from 'vue'
import type { CreateTaskRequest } from '@/types/task'

const emit = defineEmits<{
  create: [data: CreateTaskRequest]
}>()

const title = ref('')
const description = ref('')

const handleSubmit = () => {
  if (!title.value.trim()) {
    alert('Title is required')
    return
  }

  emit('create', {
    title: title.value.trim(),
    description: description.value.trim(),
  })

  title.value = ''
  description.value = ''
}
</script>

<template>
  <div class="task-form">
    <h2>Create New Task</h2>
    <form @submit.prevent="handleSubmit">
      <div class="form-group">
        <label for="title">Title *</label>
        <input
          id="title"
          v-model="title"
          type="text"
          placeholder="Enter task title"
          required
        />
      </div>
      <div class="form-group">
        <label for="description">Description</label>
        <textarea
          id="description"
          v-model="description"
          placeholder="Enter task description"
          rows="3"
        />
      </div>
      <button type="submit" class="submit-button">Add Task</button>
    </form>
  </div>
</template>

<style scoped>
.task-form {
  background: white;
  padding: 24px;
  border-radius: 8px;
  border: 1px solid #e0e0e0;
  margin-bottom: 32px;
}

.task-form h2 {
  margin: 0 0 20px 0;
  font-size: 20px;
  color: #333;
}

.form-group {
  margin-bottom: 16px;
}

.form-group label {
  display: block;
  margin-bottom: 8px;
  font-weight: 600;
  font-size: 14px;
  color: #555;
}

.form-group input,
.form-group textarea {
  width: 100%;
  padding: 10px 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 14px;
  font-family: inherit;
  box-sizing: border-box;
}

.form-group input:focus,
.form-group textarea:focus {
  outline: none;
  border-color: #4CAF50;
}

.form-group textarea {
  resize: vertical;
  min-height: 60px;
}

.submit-button {
  background: #4CAF50;
  color: white;
  border: none;
  padding: 12px 24px;
  border-radius: 4px;
  font-size: 16px;
  font-weight: 600;
  cursor: pointer;
}

.submit-button:hover {
  background: #45a049;
}
</style>
