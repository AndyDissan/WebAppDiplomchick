function setMessage(text, isError = false) {
    const message = document.getElementById("message");
    message.innerText = text;
    message.style.color = isError ? "crimson" : "#16a34a";
}

function roleRu(role) {
    if (role === "Admin") return "Администратор";
    if (role === "Viewer") return "Пользователь";
    return role;
}

async function loadUsers() {
    try {
        const token = getTokenOrRedirect();
        if (!token) return;

        const res = await fetch("/api/admin/users", {
            headers: { Authorization: "Bearer " + token }
        });

        if (!res.ok) {
            throw new Error(await res.text());
        }

        const users = await res.json();
        const table = document.getElementById("usersTable");
        table.innerHTML = "";

        if (users.length === 0) {
            renderEmptyStateRow("usersTable", 4, "Пользователи не найдены");
            return;
        }

        users.forEach(user => {
            table.innerHTML += `
                <tr>
                    <td>${user.login}</td>
                    <td>${roleRu(user.role)}</td>
                    <td>
                        <select id="role-${user.id}">
                            <option value="Viewer" ${user.role === "Viewer" ? "selected" : ""}>Пользователь</option>
                            <option value="Admin" ${user.role === "Admin" ? "selected" : ""}>Администратор</option>
                        </select>
                    </td>
                    <td>
                        <button onclick="updateRole(${user.id})">Сохранить</button>
                    </td>
                </tr>
            `;
        });

        setMessage(`Загружено пользователей: ${users.length}`);
    } catch (err) {
        console.error(err);
        setMessage("Не удалось загрузить пользователей", true);
    }
}

async function updateRole(userId) {
    try {
        const token = getTokenOrRedirect();
        if (!token) return;

        const role = document.getElementById(`role-${userId}`).value;
        const res = await fetch(`/api/admin/users/${userId}/role`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json",
                Authorization: "Bearer " + token
            },
            body: JSON.stringify({ role })
        });

        if (!res.ok) {
            throw new Error(await res.text());
        }

        setMessage("Роль пользователя обновлена");
        await loadUsers();
    } catch (err) {
        console.error(err);
        setMessage("Не удалось обновить роль", true);
    }
}

document.addEventListener("DOMContentLoaded", async () => {
    initCommonUi();
    if (getUserRole() !== "Admin") {
        setMessage("Требуется роль Admin", true);
        setTimeout(() => window.location.href = "/index.html", 1000);
        return;
    }

    await loadUsers();
});
