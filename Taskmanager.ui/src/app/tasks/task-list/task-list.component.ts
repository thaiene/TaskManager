import { Component, OnInit } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TaskService } from '../../core/services/task.service';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';

@Component({
  selector: 'app-task-list',
  templateUrl: './task-list.component.html',
  styleUrls: ['./task-list.component.scss'],
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule,
    MatChipsModule
  ]
})
export class TaskListComponent implements OnInit {
  tasks: any[] = [];

  constructor(private taskService: TaskService, private router: Router) {}

  ngOnInit(): void {
    this.loadTasks();
  }

  loadTasks() {
    this.taskService.getTasks().subscribe({
      next: (res) => (this.tasks = res),
      error: () => alert('Erro ao carregar tarefas')
    });
  }

  newTask() {
    this.router.navigate(['/tasks/new']);
  }

  editTask(task: any) {
    this.router.navigate(['/tasks/edit', task.id]);
  }

  deleteTask(id: number) {
    if (confirm('Tem certeza que deseja excluir?')) {
      this.taskService.deleteTask(id).subscribe(() => this.loadTasks());
    }
  }
}
