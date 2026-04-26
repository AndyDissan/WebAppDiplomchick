function formatDate(dateValue) {
    if (!dateValue) return "-";
    return new Date(dateValue).toLocaleString();
}

function statusColor(status) {
    if (status === "Completed") return "green";
    if (status === "Overdue") return "red";
    return "orange";
}

function statusRu(status) {
    if (status === "Completed") return "Завершено";
    if (status === "Overdue") return "Просрочено";
    if (status === "Planned") return "Запланировано";
    return status;
}

function severityRu(severity) {
    if (severity === "Critical") return "Критично";
    if (severity === "Warning") return "Предупреждение";
    if (severity === "Info") return "Инфо";
    return severity;
}

function setMessage(text, isError = false) {
    const message = document.getElementById("message");
    message.innerText = text;
    message.style.color = isError ? "crimson" : "green";
}

async function requestJson(url, options = {}) {
    const token = getTokenOrRedirect();
    if (!token) return null;

    const headers = options.headers || {};
    headers.Authorization = "Bearer " + token;
    if (!headers["Content-Type"] && options.method && options.method !== "GET") {
        headers["Content-Type"] = "application/json";
    }

    const response = await fetch(url, { ...options, headers });
    if (!response.ok) {
        const errorText = await response.text();
        throw new Error(errorText || "Request failed");
    }

    if (response.status === 204) return null;
    return await response.json();
}

async function loadEquipmentOptions() {
    const data = await requestJson("/api/equipment");
    if (!data) return;

    const select = document.getElementById("equipment");
    select.innerHTML = "<option value=''>Выберите оборудование</option>";
    data.forEach(x => {
        select.innerHTML += `<option value="${x.id}">${x.name} (${x.serialNumber})</option>`;
    });
}

function renderMaintenances(data) {
    const table = document.getElementById("maintenanceTable");
    table.innerHTML = "";
    const canManage = getUserRole() === "Admin";

    if (data.length === 0) {
        renderEmptyStateRow("maintenanceTable", 6, "Записи ТО по выбранным фильтрам отсутствуют");
        return;
    }

    data.forEach(x => {
        table.innerHTML += `
            <tr>
                <td>${x.equipmentName}</td>
                <td>${x.serialNumber}</td>
                <td>${formatDate(x.scheduledDate)}</td>
                <td>${formatDate(x.completedDate)}</td>
                <td style="color:${statusColor(x.status)}; font-weight:700">${statusRu(x.status)}</td>
                <td>
                    ${canManage && x.status !== "Completed"
                        ? `<button onclick="completeMaintenance(${x.id})">Завершить</button>`
                        : "-"}
                </td>
            </tr>
        `;
    });
}

async function loadMaintenances() {
    try {
        const status = document.getElementById("filterStatus").value;
        const from = document.getElementById("filterFrom").value;
        const to = document.getElementById("filterTo").value;

        const params = new URLSearchParams();
        if (status) params.append("status", status);
        if (from) params.append("from", from);
        if (to) params.append("to", to);

        const query = params.toString();
        const data = await requestJson("/api/maintenance" + (query ? `?${query}` : ""));
        if (!data) return;

        renderMaintenances(data);
        setMessage("Данные ТО загружены");
    } catch (err) {
        console.error(err);
        setMessage("Не удалось загрузить список ТО", true);
    }
}

async function loadPlanned() {
    try {
        const data = await requestJson("/api/maintenance/planned?days=30");
        if (!data) return;
        renderMaintenances(data);
        setMessage("Плановые ТО загружены");
    } catch (err) {
        console.error(err);
        setMessage("Не удалось загрузить плановые ТО", true);
    }
}

async function loadOverdue() {
    try {
        const data = await requestJson("/api/maintenance/overdue");
        if (!data) return;
        renderMaintenances(data);
        setMessage("Просроченные ТО загружены");
    } catch (err) {
        console.error(err);
        setMessage("Не удалось загрузить просроченные ТО", true);
    }
}

async function loadNotifications() {
    try {
        const data = await requestJson("/api/maintenance/notifications");
        if (!data) return;

        const container = document.getElementById("notifications");
        container.innerHTML = "";

        if (data.length === 0) {
            container.innerHTML = "<p>Нет уведомлений о ближайших или просроченных ТО</p>";
            return;
        }

        data.forEach(x => {
            const sev = severityRu(x.severity);
            const text = new Date(x.scheduledDate) < new Date()
                ? "ТО просрочено для выбранного оборудования"
                : "Ближайшее плановое ТО для оборудования";
            container.innerHTML += `
                <div class="notify-item ${x.severity.toLowerCase()}">
                    <strong>${sev}</strong> - ${text}
                    <div>Дата: ${formatDate(x.scheduledDate)}</div>
                    <div>Просрочка, дней: ${x.delayDays}</div>
                </div>
            `;
        });
    } catch (err) {
        console.error(err);
        setMessage("Не удалось загрузить уведомления", true);
    }
}

async function createMaintenance() {
    try {
        const equipmentId = parseInt(document.getElementById("equipment").value, 10);
        const scheduledDate = document.getElementById("scheduledDate").value;

        if (Number.isNaN(equipmentId) || !scheduledDate) {
            setMessage("Выберите оборудование и дату ТО", true);
            return;
        }

        await requestJson("/api/maintenance", {
            method: "POST",
            body: JSON.stringify({
                equipmentId: equipmentId,
                scheduledDate: new Date(scheduledDate).toISOString()
            })
        });

        setMessage("ТО успешно создано");
        document.getElementById("scheduledDate").value = "";
        await loadMaintenances();
        await loadNotifications();
    } catch (err) {
        console.error(err);
        setMessage("Не удалось создать ТО", true);
    }
}

async function completeMaintenance(id) {
    try {
        await requestJson(`/api/maintenance/${id}/complete`, {
            method: "PUT",
            body: JSON.stringify({})
        });

        setMessage("ТО отмечено как завершенное");
        await loadMaintenances();
        await loadNotifications();
    } catch (err) {
        console.error(err);
        setMessage("Не удалось завершить ТО", true);
    }
}

document.addEventListener("DOMContentLoaded", async () => {
    initCommonUi();
    if (getUserRole() !== "Admin") {
        const createButton = document.querySelector("button[onclick='createMaintenance()']");
        if (createButton) createButton.style.display = "none";
    }
    if (!getTokenOrRedirect()) return;
    await loadEquipmentOptions();
    await loadMaintenances();
    await loadNotifications();
});
