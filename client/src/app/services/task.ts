import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TaskService {
  private apiUrl = `${environment.apiUrl}/tasks`;

  constructor(private http: HttpClient) { }

  getTasks(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  // יצירת משימה חדשה
  addTask(title: string): Observable<any> {
    return this.http.post<any>(this.apiUrl, { title });
  }

  // עדכון סטטוס (PUT)
  updateTaskStatus(id: number, isCompleted: boolean): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}/status`, { isCompleted });
  }

  // מחיקה (DELETE)
  deleteTask(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}