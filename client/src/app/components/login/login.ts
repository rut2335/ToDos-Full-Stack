import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class LoginComponent {
  email = '';
  password = '';
  errorMessage = '';

  constructor(private authService: AuthService) {}

  onLogin() {
    this.authService.login(this.email, this.password).subscribe({
      next: (response) => {
        console.log('התחברות הצליחה!', response);
        alert('ברוך הבא ' + response.userName);
      },
      error: (err) => {
        console.error('שגיאה:', err);
        this.errorMessage = 'שגיאת התחברות. בדוק אימייל וסיסמה.';
      }
    });
  }
}