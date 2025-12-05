export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  displayName?: string;
  role?: string;
}

export interface AuthResponse {
  user: {
    id: string;
    email: string;
    displayName?: string;
    role: string;
  };
  accessToken?: string;
}

