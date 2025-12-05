import { Injectable, signal } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

type SupportedLang = 'uk' | 'en';

@Injectable({ providedIn: 'root' })
export class LanguageService {
  private readonly supported: SupportedLang[] = ['uk', 'en'];
  private readonly storageKey = 'selected_language';
  readonly currentLangSignal = signal<SupportedLang>('uk');

  constructor(private readonly translate: TranslateService) {
    this.translate.addLangs([...this.supported]);
    const savedLang = localStorage.getItem(this.storageKey) as SupportedLang | null;
    const browserLang = this.translate.getBrowserLang();
    const fallback: SupportedLang = savedLang && this.supported.includes(savedLang)
      ? savedLang
      : (browserLang && this.supported.includes(browserLang as SupportedLang)
        ? (browserLang as SupportedLang)
        : 'uk');

    this.translate.setDefaultLang('uk');
    this.translate.use(fallback);
    this.currentLangSignal.set(fallback);
    localStorage.setItem(this.storageKey, fallback);
    this.translate.onLangChange.subscribe(event => {
      this.currentLangSignal.set(event.lang as SupportedLang);
    });
  }

  get current(): string {
    return this.currentLangSignal();
  }

  get languages(): readonly SupportedLang[] {
    return this.supported;
  }

  switch(lang: string): void {
    if (this.supported.includes(lang as SupportedLang)) {
      this.translate.use(lang as SupportedLang);
      this.currentLangSignal.set(lang as SupportedLang);
      localStorage.setItem(this.storageKey, lang);
    }
  }
}

