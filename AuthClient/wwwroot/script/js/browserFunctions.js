"use strict";
function isJsonConvertible(value) {
    if (!value)
        return false;
    try {
        JSON.parse(value);
        return true;
    }
    catch (_a) {
        return false;
    }
}
function getOIDCToken(tokenType) {
    const field = tokenType === "IDtoken" ? "id_token" : "refresh_token";
    try {
        for (let i = 0; i < sessionStorage.length; i++) {
            const key = sessionStorage.key(i);
            if (key === null)
                continue;
            const entry = sessionStorage.getItem(key);
            if (entry === null)
                continue;
            let value;
            try {
                value = JSON.parse(entry);
            }
            catch (_a) {
                continue;
            }
            if (typeof value !== "object" || value === null)
                continue;
            //console.log("*** getOIDCToken -JSON value: ", value);
            const token = value[field];
            if (typeof token === "string" && token.length > 0) {
                return token;
            }
        }
    }
    catch (_b) {
        return null;
    }
    return null;
}
