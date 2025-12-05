import { AuthResponse } from '../models/auth.models';

/**
 * Checks if a user has a specific role
 * @param user - The user object to check
 * @param role - The role to check for ('Admin', 'User', etc.)
 * @returns true if the user has the role, false otherwise
 */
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

