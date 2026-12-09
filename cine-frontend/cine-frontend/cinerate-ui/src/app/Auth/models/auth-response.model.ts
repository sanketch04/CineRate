export interface AuthResponse {
  userId: number;
  userName: string;
  displayName: string;
  email: string;
  profileImageUrl: string | null;
  role: string;
  expiresAtUtc: string;
}
