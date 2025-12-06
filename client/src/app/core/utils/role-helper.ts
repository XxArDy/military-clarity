import { AuthResponse } from '../models/auth.models';

export function hasRole(user: AuthResponse['user'] | null, role: string): boolean {
  if (!user) return false;
  
  return (
    user.role === role ||
    (role === 'Admin' && (user.role === 'Admin' || user.role === '2')) ||
    (role === 'User' &&
      (user.role === 'Creator' ||
        user.role === 'Donor' ||
        user.role === '1' ||
        user.role === '0'))
  );
}

