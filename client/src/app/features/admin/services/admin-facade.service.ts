import { Injectable, inject } from '@angular/core';
import { Observable, BehaviorSubject, Subject, combineLatest } from 'rxjs';
import { map, startWith, switchMap, takeUntil } from 'rxjs/operators';
import { AdminService } from '../../../core/services/admin.service';
import { CampaignService } from '../../../core/services/campaign.service';
import { UserDto } from '../../../core/models/admin.models';
import { CampaignDto } from '../../../core/models/campaign.models';

export interface PagedResult<T> {
  items: T[];
  page: number;
  totalPages: number;
  totalCount: number;
}

@Injectable()
export class AdminFacadeService {
  private static readonly PAGE_SIZE = 10;

  private readonly adminService = inject(AdminService);
  private readonly campaignService = inject(CampaignService);

  private readonly destroy$ = new Subject<void>();
  private readonly reload$ = new Subject<void>();

  private readonly usersSearch$ = new BehaviorSubject<string>('');
  private readonly campaignsSearch$ = new BehaviorSubject<string>('');
  private readonly usersPage$ = new BehaviorSubject<number>(1);
  private readonly campaignsPage$ = new BehaviorSubject<number>(1);

  readonly usersPaged$: Observable<PagedResult<UserDto>>;
  readonly campaignsPaged$: Observable<PagedResult<CampaignDto>>;
  readonly loading$: Observable<boolean>;

  constructor() {
    const usersSource$ = this.reload$.pipe(
      startWith(null),
      switchMap(() => this.adminService.getAllUsers()),
      map((users) => users || []),
      takeUntil(this.destroy$)
    );

    const campaignsSource$ = this.reload$.pipe(
      startWith(null),
      switchMap(() => this.campaignService.getAllPaginated(1, 1000)),
      map((response) => {
        if (!response || !response.items) return [];
        return Array.isArray(response.items) ? response.items : [];
      }),
      takeUntil(this.destroy$)
    );

    this.usersPaged$ = combineLatest([usersSource$, this.usersSearch$, this.usersPage$]).pipe(
      map(([users, search, page]) => this.paginateAndFilter(users, search, page, this.filterUsers))
    );

    this.campaignsPaged$ = combineLatest([
      campaignsSource$,
      this.campaignsSearch$,
      this.campaignsPage$,
    ]).pipe(
      map(([campaigns, search, page]) =>
        this.paginateAndFilter(campaigns, search, page, this.filterCampaigns)
      )
    );

    this.loading$ = this.usersPaged$.pipe(
      map(() => false),
      startWith(true),
      takeUntil(this.destroy$)
    );
  }

  setUsersSearch(term: string): void {
    this.usersSearch$.next(term);
    this.usersPage$.next(1);
  }

  setCampaignsSearch(term: string): void {
    this.campaignsSearch$.next(term);
    this.campaignsPage$.next(1);
  }

  goToUsersPage(page: number): void {
    this.usersPage$.next(page);
  }

  goToCampaignsPage(page: number): void {
    this.campaignsPage$.next(page);
  }

  reload(): void {
    this.reload$.next();
  }

  verifyUser(userId: string): Observable<void> {
    return this.adminService.verifyUser(userId);
  }

  blockUser(userId: string): Observable<void> {
    return this.adminService.blockUser(userId);
  }

  unblockUser(userId: string): Observable<void> {
    return this.adminService.unblockUser(userId);
  }

  closeCampaign(campaignId: string): Observable<{ winnerParticipantId: string }> {
    return this.adminService.closeCampaign(campaignId);
  }

  destroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private paginateAndFilter<T>(
    items: T[],
    search: string,
    page: number,
    filterFn: (items: T[], term: string) => T[]
  ): PagedResult<T> {
    if (!Array.isArray(items)) {
      return {
        items: [],
        page: 1,
        totalPages: 1,
        totalCount: 0,
      };
    }

    const term = search.toLowerCase().trim();
    const filtered = term ? filterFn(items, term) : items;

    const totalCount = filtered.length;
    const totalPages = Math.max(1, Math.ceil(totalCount / AdminFacadeService.PAGE_SIZE));
    const safePage = Math.min(Math.max(page, 1), totalPages);
    const startIndex = (safePage - 1) * AdminFacadeService.PAGE_SIZE;

    return {
      items: Array.isArray(filtered)
        ? filtered.slice(startIndex, startIndex + AdminFacadeService.PAGE_SIZE)
        : [],
      page: safePage,
      totalPages,
      totalCount,
    };
  }

  private filterUsers(users: UserDto[], term: string): UserDto[] {
    return users.filter(
      (u) =>
        u.email?.toLowerCase().includes(term) ||
        (u.displayName || '').toLowerCase().includes(term) ||
        (u.role || '').toLowerCase().includes(term)
    );
  }

  private filterCampaigns(campaigns: CampaignDto[], term: string): CampaignDto[] {
    return campaigns.filter(
      (c) =>
        c.title?.toLowerCase().includes(term) ||
        (c.status || '').toLowerCase().includes(term) ||
        (c.description || '').toLowerCase().includes(term)
    );
  }
}
