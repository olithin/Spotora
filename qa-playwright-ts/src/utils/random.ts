import crypto from 'crypto';

export function randomSuffix(length = 8): string {
  return crypto.randomBytes(length).toString('hex').slice(0, length);
}

export function randomEmail(prefix = 'testuser'): string {
  return `${prefix}+${randomSuffix(6)}@test.spotora.dev`;
}

export function randomInt(min: number, max: number): number {
  return Math.floor(Math.random() * (max - min + 1)) + min;
}
