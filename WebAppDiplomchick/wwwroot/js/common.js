function readToken() {
    return localStorage.getItem("token");
}

function getTokenOrRedirect() {
    const token = readToken();
    if (!token) {
        window.location.href = "/login.html";
        return null;
    }
    return token;
}

function parseJwtPayload(token) {
    try {
        const parts = token.split(".");
        if (parts.length < 2) return null;
        const base64 = parts[1].replace(/-/g, "+").replace(/_/g, "/");
        const json = decodeURIComponent(atob(base64).split("").map(c => {
            return "%" + ("00" + c.charCodeAt(0).toString(16)).slice(-2);
        }).join(""));
        return JSON.parse(json);
    } catch {
        return null;
    }
}

function getUserRole() {
    const token = readToken();
    if (!token) return null;
    const payload = parseJwtPayload(token);
    if (!payload) return null;
    return payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] || payload.role || null;
}

function logout() {
    localStorage.removeItem("token");
    window.location.href = "/login.html";
}

function applyTheme(theme) {
    const value = theme === "dark" ? "dark" : "light";
    document.documentElement.setAttribute("data-theme", value);
    localStorage.setItem("theme", value);
    const toggle = document.getElementById("themeToggle");
    if (toggle) {
        toggle.setAttribute("data-theme-state", value);
        const title = value === "dark" ? "Переключить на светлую тему" : "Переключить на темную тему";
        toggle.setAttribute("title", title);
    }
}

function toggleTheme() {
    const current = document.documentElement.getAttribute("data-theme") || "light";
    applyTheme(current === "dark" ? "light" : "dark");
}

function applySavedTheme() {
    const saved = localStorage.getItem("theme") || "light";
    applyTheme(saved);
}

function configureRoleUi() {
    const role = getUserRole();
    const adminOnlyLinks = document.querySelectorAll(".admin-link");
    adminOnlyLinks.forEach(x => {
        x.style.display = role === "Admin" ? "" : "none";
    });
}

function initCommonUi() {
    applySavedTheme();
    configureRoleUi();
    requestAnimationFrame(() => {
        document.body.classList.add("page-ready");
    });
}

function renderEmptyStateRow(tableBodyId, columns, message) {
    const body = document.getElementById(tableBodyId);
    if (!body) return;
    body.innerHTML = `<tr><td class="table-empty" colspan="${columns}">${message}</td></tr>`;
}
