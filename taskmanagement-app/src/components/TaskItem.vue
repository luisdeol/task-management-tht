<script setup lang="ts">
import type { TaskItem } from '@/types/task'

defineProps<{
  task: TaskItem
}>()

const emit = defineEmits<{
  toggle: [id: string]
}>()
</script>

<template>
  <div class="task-item" :class="{ completed: task.isDone }">
    <input
      type="checkbox"
      :checked="task.isDone"
      @change="emit('toggle', task.id)"
      class="task-checkbox"
    />
    <div class="task-content">
      <h3 class="task-title">{{ task.title }}</h3>
      <p class="task-description">{{ task.description }}</p>
    </div>
  </div>
</template>

<style scoped>
.task-item {
  display: flex;
  align-items: flex-start;
  gap: 12px;
  padding: 16px;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  background: white;
  transition: all 0.2s;
}

.task-item:hover {
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.task-item.completed {
  opacity: 0.7;
  background: #f5f5f5;
}

.task-checkbox {
  margin-top: 4px;
  width: 20px;
  height: 20px;
  cursor: pointer;
}

.task-content {
  flex: 1;
}

.task-title {
  margin: 0 0 8px 0;
  font-size: 18px;
  font-weight: 600;
  color: #333;
}

.task-item.completed .task-title {
  text-decoration: line-through;
  color: #999;
}

.task-description {
  margin: 0;
  font-size: 14px;
  color: #666;
  line-height: 1.5;
}

.task-item.completed .task-description {
  color: #999;
}
</style>
