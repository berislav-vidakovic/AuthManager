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
  tokenEndpoint: string;
}

type OIDCTokenResult = {
  idToken: string;
  refreshToken: string;
};

async function refreshEntraIDtoken(oidcTokenRequest: OIDCTokenRequest): Promise<OIDCTokenResult> {

  const body = new URLSearchParams({
    client_id: oidcTokenRequest.client_id,
    grant_type: oidcTokenRequest.grant_type,
    refresh_token: oidcTokenRequest.refresh_token,
    scope: oidcTokenRequest.scope
  });

  const response = await fetch(
    oidcTokenRequest.tokenEndpoint,
    {
      method: "POST",
      headers: { "Content-Type": "application/x-www-form-urlencoded" },
      body,
    },
  );

  let payload: unknown;
  try {
    payload = await response.json();
  } catch {
    throw new Error(`Entra token request returned an invalid response (${response.status}).`);
  }

  if (typeof payload !== "object" || payload === null) {
    throw new Error("Entra token request returned an invalid response.");
  }

  const result = payload as Record<string, unknown>;

  if (!response.ok) {
    const description =
      typeof result.error_description === "string"
        ? result.error_description
        : `HTTP ${response.status}`;
    throw new Error(`Entra token refresh failed: ${description}`);
  }
  
  if (typeof result.id_token !== "string" || result.id_token.length === 0) {
    throw new Error("Entra refresh response did not contain an ID token.");
  }

  return {
    idToken: result.id_token,
    refreshToken: result.refresh_token as string
  };
}

function getRefreshToken(): string {
  return sessionStorage.getItem(REF_TOKEN_KEY);
}

function setRefreshToken(refreshToken: string): void {
  sessionStorage.setItem(REF_TOKEN_KEY, refreshToken);
  //console.log("Refresh token stored in sessionStorage: ", refreshToken.slice(0, 15));
}

function extractAndSetRefreshToken(): void {
  const refToken = getOIDCToken("RefreshToken");
  setRefreshToken(refToken);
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
