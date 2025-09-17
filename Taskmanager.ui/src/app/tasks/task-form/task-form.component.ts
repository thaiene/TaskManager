import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TaskService } from '../../core/services/task.service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-task-form',
  templateUrl: './task-form.component.html',
  styleUrls: ['./task-form.component.scss'],
  standalone: true,
  imports: [
    FormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatCardModule
  ]
})
export class TaskFormComponent implements OnInit {
  task: any = { title: '', description: '', status: 'Pendente' };
  isEdit = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private taskService: TaskService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit = true;
      this.taskService.getTasks().subscribe((tasks) => {
        const existing = tasks.find((t: any) => t.id == id);
        if (existing) this.task = existing;
      });
    }
  }

  onSubmit() {
    if (this.isEdit) {
      this.taskService.updateTask(this.task.id, this.task).subscribe({
        next: () => this.router.navigate(['/tasks']),
        error: (err) => {
          console.error('Erro ao atualizar tarefa:', err);
          alert('Erro ao atualizar tarefa, tente novamente.');
        }
      });
    } else {
      this.taskService.createTask(this.task).subscribe({
        next: () => this.router.navigate(['/tasks']),
        error: (err) => {
          console.error('Erro ao criar tarefa:', err);
          alert('Erro ao criar tarefa, tente novamente.');
        }
      });
    }
  }

  cancel() {
    this.router.navigate(['/tasks']);
  }
}
