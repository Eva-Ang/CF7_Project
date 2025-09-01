import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import axios from 'axios';
@Component({
  selector: 'app-login-dialog',
  templateUrl: './login-dialog.html',
  imports: [FormsModule],
  styleUrls: ['./login-dialog.css']
})
export class LoginDialogComponent {
  username: string = '';
  password: string = '';

  @Output() login = new EventEmitter<void>();
  @Output() close = new EventEmitter<void>();

  async onSubmit() {
    try {
      const response = await axios.post('http://localhost:5211/Login/login', {
        username: this.username,
        password: this.password
      });
      const token = response.data.token;
      localStorage.setItem('auth_token', token);
      this.onClose();
      this.login.emit();
    } catch (error: any) {
      console.error('Login failed:', error);
      alert('Login failed. Please try again.');
    }
  }

  onClose() {
    this.close.emit();
  }
}
