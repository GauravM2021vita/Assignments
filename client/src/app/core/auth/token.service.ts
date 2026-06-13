import { Injectable } from '@angular/core';
import { LoginResponse } from '../models/auth.models';

interface JwtPayload {
  exp?: number;
  unique_name?: string;
  name?: string;
  sub?: string;
}

@Injectable({ providedIn: 'root' })
export class TokenService {
  private readonly tokenKey = 'unit-conversion.access-token';
  private readonly usernameKey = 'unit-conversion.username';

  storeToken(response: LoginResponse): void {
    localStorage.setItem(this.tokenKey, response.accessToken);
    localStorage.setItem(this.usernameKey, response.username);
  }

  getToken(): string | null {
    const token = localStorage.getItem(this.tokenKey);
    if (!token || this.isExpired(token)) {
      this.clear();
      return null;
    }

    return token;
  }

  getUsername(): string | null {
    return localStorage.getItem(this.usernameKey) ?? this.decodePayload(this.getToken())?.unique_name ?? null;
  }

  isAuthenticated(): boolean {
    return this.getToken() !== null;
  }

  clear(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.usernameKey);
  }

  private isExpired(token: string): boolean {
    const payload = this.decodePayload(token);
    if (!payload?.exp) {
      return true;
    }

    return Date.now() >= payload.exp * 1000;
  }

  private decodePayload(token: string | null): JwtPayload | null {
    if (!token) {
      return null;
    }

    const [, payload] = token.split('.');
    if (!payload) {
      return null;
    }

    try {
      const normalized = payload.replace(/-/g, '+').replace(/_/g, '/');
      return JSON.parse(atob(normalized)) as JwtPayload;
    } catch {
      return null;
    }
  }
}

