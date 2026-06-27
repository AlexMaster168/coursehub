export function decodeTokenPayload(token: string): { exp?: number; [key: string]: any } | null {
  try {
    const payload = token.split('.')[1];
    return JSON.parse(atob(payload));
  } catch {
    return null;
  }
}

export function isTokenExpired(token: string): boolean {
  const payload = decodeTokenPayload(token);
  if (!payload?.exp) return false;
  return Date.now() >= (payload.exp * 1000) - 30_000;
}
