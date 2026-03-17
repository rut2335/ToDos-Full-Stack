import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms'; // חייבים בשביל ה-Input
import { TaskService } from '../../services/task';
import { AuthService } from '../../services/auth.service'; // אל תשכחי להזריק ב-constructor

@Component({
  selector: 'app-tasks',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tasks.html'
})
export class TasksComponent implements OnInit {
  tasks: any[] = [];
  newTaskTitle = '';

  constructor(private taskService: TaskService, private authService: AuthService) { }

  ngOnInit() {
    this.loadTasks();
  }

  loadTasks() {
    this.taskService.getTasks().subscribe(data => this.tasks = data);
  }

  addNewTask() {
    if (!this.newTaskTitle.trim()) return;

    this.taskService.addTask(this.newTaskTitle).subscribe(() => {
      this.newTaskTitle = ''; // איפוס השדה
      this.loadTasks(); // רענון הרשימה
    });
  }

  toggleStatus(task: any) {
    this.taskService.updateTaskStatus(task.id, !task.isCompleted).subscribe(() => {
      this.loadTasks();
    });
  }

  deleteTask(id: number) {
    if (confirm('בטוח שברצונך למחוק?')) {
      this.taskService.deleteTask(id).subscribe(() => {
        this.loadTasks();
      });
    }
  }

  onLogout() {
    this.authService.logout();
  }

}