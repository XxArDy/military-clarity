import { TranslateService } from '@ngx-translate/core';

/**
 * Translates authentication error messages from backend to user-friendly localized messages
 */
export function translateAuthError(error: string, translateService: TranslateService): string {
  const lowerError = error.toLowerCase();

  if (lowerError.includes('уже існує') || lowerError.includes('already exists')) {
    return translateService.instant('auth.errors.userExists');
  }
  if (lowerError.includes('невірна') || lowerError.includes('invalid')) {
    return translateService.instant('auth.errors.invalidCredentials');
  }
  if (lowerError.includes('мінімум 6') || lowerError.includes('at least 6')) {
    return translateService.instant('auth.errors.passwordTooShort');
  }
  if (lowerError.includes('цифру') || lowerError.includes('digit')) {
    return translateService.instant('auth.errors.passwordRequiresDigit');
  }
  if (lowerError.includes('малу літеру') || lowerError.includes('lowercase')) {
    return translateService.instant('auth.errors.passwordRequiresLower');
  }
  if (lowerError.includes('велику літеру') || lowerError.includes('uppercase')) {
    return translateService.instant('auth.errors.passwordRequiresUpper');
  }
  if (lowerError.includes('email') || lowerError.includes('пошта')) {
    return translateService.instant('auth.errors.invalidEmail');
  }

  return error;
}

