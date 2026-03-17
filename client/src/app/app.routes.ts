import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login';
import { TasksComponent } from './components/tasks/tasks';
import { authGuard } from './guards/auth-guard';

export const routes: Routes = [
  { path: '', component: LoginComponent },
  { path: 'login', component: LoginComponent },
  { path: 'tasks', component: TasksComponent, canActivate: [authGuard] }
];