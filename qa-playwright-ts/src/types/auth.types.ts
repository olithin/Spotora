export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponseBody {
  token: string;
  email: string;
  role: string;
}
