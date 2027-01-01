const REF_TOKEN_KEY = "X-Refresh-Token";

function isJsonConvertible(value: string | null): boolean {
  if (!value) return false;
  try {
    JSON.parse(value);
    return true;
  } catch {
    return false;
  }
}

class OIDCTokenRequest {
  grant_type: string;
  client_id: string;
  scope: string;
  refresh_token: string;
 }

async function refreshEntraIDtoken(oidcTokenRequest: OIDCTokenRequest): Promise<any> {
  console.log("refreshEntraIDtoken called with request: ", oidcTokenRequest);
  return "newIDtoken"; 
}

function getRefreshToken(): string {
  return sessionStorage.getItem(REF_TOKEN_KEY);
}

function setRefreshToken(): void {
  const refToken = getOIDCToken("RefreshToken");
  sessionStorage.setItem(REF_TOKEN_KEY, refToken);
}

function getOIDCToken(tokenType: "IDtoken" | "RefreshToken"): string | null {
  const field = tokenType === "IDtoken" ? "id_token" : "refresh_token";

  try {
    for (let i = 0; i < sessionStorage.length; i++) {
      const key = sessionStorage.key(i);
      if (key === null) continue;

      const entry = sessionStorage.getItem(key);
      if (entry === null) continue;

      let value: unknown;
      try {
        value = JSON.parse(entry);
      } catch {
        continue;
      }

      if (typeof value !== "object" || value === null) continue;
      //console.log("*** getOIDCToken -JSON value: ", value);

      const token = (value as Record<string, unknown>)[field];
      if (typeof token === "string" && token.length > 0) {
        return token;
      }
    }
  } catch {
    return null;
  }

  return null;
}
