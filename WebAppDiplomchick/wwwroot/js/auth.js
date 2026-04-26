async function login() {
    const loginMessage = document.getElementById("loginMessage");
    loginMessage.innerText = "";

    const res = await fetch("/api/auth/login", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            login: document.getElementById("login").value,
            password: document.getElementById("password").value
        })
    });

    if (!res.ok) {
        loginMessage.innerText = "Ошибка входа. Проверьте логин и пароль.";
        loginMessage.style.color = "crimson";
        return;
    }

    const data = await res.json();

    localStorage.setItem("token", data.token);
    window.location.href = "/index.html";
}

function toggleRegisterPanel(showRegister) {
    const loginPanel = document.getElementById("loginPanel");
    const registerPanel = document.getElementById("registerPanel");

    if (showRegister) {
        loginPanel.classList.remove("open");
        loginPanel.classList.add("slide-up-hidden");
        registerPanel.classList.remove("slide-up-hidden");
        registerPanel.classList.add("open");
    } else {
        registerPanel.classList.remove("open");
        registerPanel.classList.add("slide-up-hidden");
        loginPanel.classList.remove("slide-up-hidden");
        loginPanel.classList.add("open");
    }
}

async function register() {
    const loginMessage = document.getElementById("loginMessage");
    loginMessage.innerText = "";

    const payload = {
        login: document.getElementById("regLogin").value.trim(),
        fullName: document.getElementById("regFullName").value.trim(),
        email: document.getElementById("regEmail").value.trim(),
        password: document.getElementById("regPassword").value,
        confirmPassword: document.getElementById("regConfirmPassword").value
    };

    const res = await fetch("/api/auth/register", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(payload)
    });

    if (!res.ok) {
        const text = await res.text();
        loginMessage.innerText = "Ошибка регистрации: " + text;
        loginMessage.style.color = "crimson";
        return;
    }

    loginMessage.innerText = "Регистрация выполнена. Теперь можно войти.";
    loginMessage.style.color = "#16a34a";
    document.getElementById("regLogin").value = "";
    document.getElementById("regFullName").value = "";
    document.getElementById("regEmail").value = "";
    document.getElementById("regPassword").value = "";
    document.getElementById("regConfirmPassword").value = "";

    toggleRegisterPanel(false);
    document.getElementById("login").value = payload.login;
}

document.addEventListener("DOMContentLoaded", () => {
    initCommonUi();
    if (localStorage.getItem("token")) {
        window.location.href = "/index.html";
    }
});