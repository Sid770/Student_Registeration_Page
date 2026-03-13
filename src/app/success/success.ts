import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-success',
  standalone: true,
  templateUrl: './success.html',
  styleUrl: './success.css'
})
export class SuccessComponent {
  constructor(private router: Router, private auth: AuthService) {}

  registerAnother() {
    this.router.navigate(['/register']);
  }

  logout() {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
