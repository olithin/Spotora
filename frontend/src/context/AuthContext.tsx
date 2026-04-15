import { createContext, useContext, useState, useCallback, useEffect, type ReactNode } from 'react';
import { authService } from '../api';
import type { LoginRequest, RegisterRequest } from '../types';

interface AuthState {
  token: string | null;
  email: string | null;
  role: string | null;
  isAuthenticated: boolean;
}

interface AuthContextValue extends AuthState {
  login: (data: LoginRequest) => Promise<void>;
  register: (data: RegisterRequest) => Promise<void>;
  logout: () => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

const TOKEN_KEY = 'auth_token';
const EMAIL_KEY = 'auth_email';
const ROLE_KEY = 'auth_role';

function loadPersistedAuth(): AuthState {
  const token = localStorage.getItem(TOKEN_KEY);
  const email = localStorage.getItem(EMAIL_KEY);
  const role = localStorage.getItem(ROLE_KEY);
  return { token, email, role, isAuthenticated: !!token };
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<AuthState>(loadPersistedAuth);

  useEffect(() => {
    if (state.token) {
      localStorage.setItem(TOKEN_KEY, state.token);
      localStorage.setItem(EMAIL_KEY, state.email ?? '');
      localStorage.setItem(ROLE_KEY, state.role ?? '');
    } else {
      localStorage.removeItem(TOKEN_KEY);
      localStorage.removeItem(EMAIL_KEY);
      localStorage.removeItem(ROLE_KEY);
    }
  }, [state]);

  const login = useCallback(async (data: LoginRequest) => {
    const res = await authService.login(data);
    if (res.success && res.data) {
      setState({
        token: res.data.token,
        email: res.data.email,
        role: res.data.role,
        isAuthenticated: true,
      });
    } else {
      throw new Error(res.message ?? 'Login failed');
    }
  }, []);

  const register = useCallback(async (data: RegisterRequest) => {
    const res = await authService.register(data);
    if (res.success && res.data) {
      setState({
        token: res.data.token,
        email: res.data.email,
        role: res.data.role,
        isAuthenticated: true,
      });
    } else {
      throw new Error(res.message ?? 'Registration failed');
    }
  }, []);

  const logout = useCallback(() => {
    setState({ token: null, email: null, role: null, isAuthenticated: false });
  }, []);

  return (
    <AuthContext.Provider value={{ ...state, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth(): AuthContextValue {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within AuthProvider');
  return ctx;
}
