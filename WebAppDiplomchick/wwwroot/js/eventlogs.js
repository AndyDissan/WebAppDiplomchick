function setMessage(text, isError = false) {
    const message = document.getElementById("message");
    message.innerText = text;
    message.style.color = isError ? "crimson" : "green";
}

async function loadLogs() {
    try {
        const token = getTokenOrRedirect();
        if (!token) return;

        const action = document.getElementById("action").value.trim();
        const entityType = document.getElementById("entityType").value.trim();
        const userLogin = document.getElementById("userLogin").value.trim();
        const from = document.getElementById("from").value;
        const to = document.getElementById("to").value;
        const take = document.getElementById("take").value;

        const params = new URLSearchParams();
        if (action) params.append("action", action);
        if (entityType) params.append("entityType", entityType);
        if (userLogin) params.append("userLogin", userLogin);
        if (from) params.append("from", from);
        if (to) params.append("to", to);
        if (take) params.append("take", take);

        const res = await fetch("/api/event-logs?" + params.toString(), {
            headers: {
                Authorization: "Bearer " + token
            }
        });

        if (!res.ok) {
            const text = await res.text();
            throw new Error(text || "Failed to load event logs");
        }

        const data = await res.json();
        const table = document.getElementById("table");
        table.innerHTML = "";

        if (data.length === 0) {
            renderEmptyStateRow("table", 6, "По выбранным фильтрам записи не найдены");
            setMessage("Загружено 0 записей");
            return;
        }

        data.forEach(x => {
            table.innerHTML += `
                <tr>
                    <td>${new Date(x.createdAt).toISOString()}</td>
                    <td>${x.userLogin ?? "-"}</td>
                    <td>${x.action}</td>
                    <td>${x.entityType}</td>
                    <td>${x.entityId ?? "-"}</td>
                    <td>${x.details ?? "-"}</td>
                </tr>
            `;
        });

        setMessage(`Загружено записей: ${data.length}`);
    } catch (err) {
        console.error(err);
        setMessage("Не удалось загрузить журнал (требуется роль Admin)", true);
    }
}

async function exportPdf() {
    try {
        const token = getTokenOrRedirect();
        if (!token) return;

        const action = document.getElementById("action").value.trim();
        const entityType = document.getElementById("entityType").value.trim();
        const userLogin = document.getElementById("userLogin").value.trim();
        const from = document.getElementById("from").value;
        const to = document.getElementById("to").value;
        const take = document.getElementById("take").value;

        const params = new URLSearchParams();
        if (action) params.append("action", action);
        if (entityType) params.append("entityType", entityType);
        if (userLogin) params.append("userLogin", userLogin);
        if (from) params.append("from", from);
        if (to) params.append("to", to);
        if (take) params.append("take", take);

        const url = "/api/event-logs/export/pdf?" + params.toString();
        const res = await fetch(url, {
            headers: { Authorization: "Bearer " + token }
        });
        if (!res.ok) {
            throw new Error(await res.text());
        }

        const blob = await res.blob();
        const downloadUrl = window.URL.createObjectURL(blob);
        const a = document.createElement("a");
        a.href = downloadUrl;
        a.download = "event-logs.pdf";
        document.body.appendChild(a);
        a.click();
        a.remove();
        window.URL.revokeObjectURL(downloadUrl);
        setMessage("PDF успешно сформирован");
    } catch (err) {
        console.error(err);
        setMessage("Ошибка экспорта PDF", true);
    }
}

document.addEventListener("DOMContentLoaded", async () => {
    initCommonUi();
    if (getUserRole() !== "Admin") {
        setMessage("Требуется роль Admin", true);
        setTimeout(() => window.location.href = "/index.html", 1200);
        return;
    }
    await loadLogs();
});
