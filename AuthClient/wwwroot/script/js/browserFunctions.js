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
function getOIDCIdToken(tokenType) {
    try {
        const keys = Object.keys(sessionStorage);
        for (let i = 0; i < keys.length; i++) {
            const entry = sessionStorage.getItem(sessionStorage.key(i));
            if (!isJsonConvertible(entry))
                continue;
            const json = JSON.parse(entry);
            if (tokenType !== undefined &&
                tokenType !== null &&
                json.credentialType !== undefined &&
                json.credentialType === tokenType &&
                json.secret) {
                return json.secret;
            }
            else if (json.credentialType !== undefined &&
                json.credentialType === "IdToken" &&
                json.secret) {
                return json.secret;
            }
            else if (json.id_token !== undefined && json.id_token !== "") {
                return json.id_token;
            }
        }
        const params = new URLSearchParams(window.location.search);
        const idTokenFromQuery = params.get("id_token");
        if (idTokenFromQuery) {
            return idTokenFromQuery;
        }
        if (window.location.href.indexOf("#id_token") !== -1) {
            return window.location.href.split("id_token=")[1].split("&")[0];
        }
        return null;
    }
    catch (err) {
        console.log(err);
    }
    return null;
}
