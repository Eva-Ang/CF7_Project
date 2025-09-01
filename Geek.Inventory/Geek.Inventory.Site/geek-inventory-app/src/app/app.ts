import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AppHeader } from './components/app-header/app-header';
import { MainContent } from './components/content/main-content/main-content';
import { LoginDialogComponent } from './components/modals/login-dialog/login-dialog';
@Component({
  selector: 'app-root',
  imports: [RouterOutlet, AppHeader, MainContent, LoginDialogComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  isModalOpen = true;
  isLoggedIn = false;
  async handleLogin() {

    this.isLoggedIn = true;
    this.isModalOpen = false;
  }
}
