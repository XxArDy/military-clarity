import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';
import { UserDto } from '../../../../core/services/admin.service';
import { PaginationComponent } from '../../../../core/components/pagination/pagination.component';

export interface PagedResult<T> {
  items: T[];
  page: number;
  totalPages: number;
  totalCount: number;
}

@Component({
  selector: 'app-admin-users-table',
  standalone: true,
  imports: [CommonModule, TranslateModule, PaginationComponent],
  templateUrl: './admin-users-table.component.html',
  styleUrls: ['./admin-users-table.component.css'],
})
export class AdminUsersTableComponent {
  @Input() usersPage!: PagedResult<UserDto>;
  @Input() loading = false;
  @Output() verifyUser = new EventEmitter<string>();
  @Output() blockUser = new EventEmitter<string>();
  @Output() unblockUser = new EventEmitter<string>();
  @Output() pageChange = new EventEmitter<number>();

  onVerifyUser(userId: string): void {
    this.verifyUser.emit(userId);
  }

  onBlockUser(userId: string): void {
    this.blockUser.emit(userId);
  }

  onUnblockUser(userId: string): void {
    this.unblockUser.emit(userId);
  }

  onPageChange(page: number): void {
    this.pageChange.emit(page);
  }

  trackByUserId = (_: number, user: UserDto) => user.id;
}

