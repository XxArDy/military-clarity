import { Component, inject, EventEmitter, Output, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { Subject, takeUntil } from 'rxjs';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login-modal',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './login-modal.component.html',
  styleUrls: ['./login-modal.component.css'],
})
export class LoginModalComponent implements OnDestroy {
  private readonly authService = inject(AuthService);
  private readonly translate = inject(TranslateService);
  private readonly destroy$ = new Subject<void>();

  @Output() closeEvent = new EventEmitter<void>();

  email = '';
  password = '';
  displayName = '';
  loading = false;
  error = '';
  showRegister = false;

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  close(): void {
    this.closeEvent.emit();
    this.error = '';
    this.email = '';
    this.password = '';
    this.displayName = '';
    this.showRegister = false;
  }

  onSubmit(): void {
    this.loading = true;
    this.error = '';

    const authRequest = this.showRegister
      ? this.authService.register({
          email: this.email,
          password: this.password,
          displayName: this.displayName || undefined,
        })
      : this.authService.login({ email: this.email, password: this.password });

    authRequest.pipe(takeUntil(this.destroy$)).subscribe({
      next: () => {
        this.loading = false;
        this.close();
      },
      error: (err: any) => {
        this.error = this.authService.parseAuthError(err, this.translate, this.showRegister);
        this.loading = false;
      },
    });
  }
}
