async function load() {
    const token = getTokenOrRedirect();
    if (!token) return;
    const message = document.getElementById("message");

    const res = await fetch("/api/equipment", {
        headers: {
            "Authorization": "Bearer " + token
        }
    });

    if (!res.ok) {
        const errorText = await res.text();
        console.error("GET /api/equipment failed:", errorText);
        message.innerText = "Не удалось загрузить список оборудования";
        message.style.color = "crimson";
        return;
    }

    const data = await res.json();
    updateStats(data);

    const table = document.getElementById("table");
    table.innerHTML = "";

    if (data.length === 0) {
        renderEmptyStateRow("table", 5, "Оборудование не найдено");
        message.innerText = "";
        return;
    }

    data.forEach(x => {
        const statusRu = toStatusRu(x.status);
        table.innerHTML += `
            <tr>
                <td>${x.name}</td>
                <td>${x.serialNumber}</td>
                <td>${x.departmentName ?? "-"}</td>
                <td>${x.supplierName ?? "-"}</td>
                <td style="color:${getColor(x.status)}">
                    ${statusRu}
                </td>
            </tr>
        `;
    });

    message.innerText = "";
}
function updateStats(data) {

    document.getElementById("total").innerText = data.length;

    document.getElementById("active").innerText =
        data.filter(x => x.status === "Active").length;

    document.getElementById("warning").innerText =
        data.filter(x => x.status === "Warning").length;

    document.getElementById("critical").innerText =
        data.filter(x => x.status === "Critical").length;
}

async function updateAdvancedStats() {
    const token = getTokenOrRedirect();
    if (!token) return;

    const maintRes = await fetch("/api/maintenance/overdue", {
        headers: { "Authorization": "Bearer " + token }
    });

    const stockRes = await fetch("/api/spare-parts/low-stock", {
        headers: { "Authorization": "Bearer " + token }
    });

    if (maintRes.ok) {
        const overdue = await maintRes.json();
        document.getElementById("overdueMaint").innerText = overdue.length;
    }

    if (stockRes.ok) {
        const lowStock = await stockRes.json();
        document.getElementById("lowStock").innerText = lowStock.length;
    }
}

async function loadDropdowns() {
    const token = getTokenOrRedirect();
    if (!token) return;
    const message = document.getElementById("message");

    const depRes = await fetch("/api/departments", {
        headers: { "Authorization": "Bearer " + token }
    });

    const supRes = await fetch("/api/suppliers", {
        headers: { "Authorization": "Bearer " + token }
    });

    if (!depRes.ok || !supRes.ok) {
        console.error("Failed to load dropdowns", depRes.status, supRes.status);
        message.innerText = "Не удалось загрузить справочники отделений/поставщиков";
        message.style.color = "crimson";
        return;
    }

    const deps = await depRes.json();
    const sups = await supRes.json();

    const depSelect = document.getElementById("department");
    const supSelect = document.getElementById("supplier");
    depSelect.innerHTML = "<option value=''>Выберите отделение</option>";
    supSelect.innerHTML = "<option value=''>Выберите поставщика</option>";

    deps.forEach(d => {
        depSelect.innerHTML += `<option value="${d.id}">${d.name}</option>`;
    });

    sups.forEach(s => {
        supSelect.innerHTML += `<option value="${s.id}">${s.name}</option>`;
    });
}


async function createEquipment() {
    const token = getTokenOrRedirect();
    if (!token) return;
    const message = document.getElementById("message");
    const departmentId = parseInt(document.getElementById("department").value, 10);
    const supplierId = parseInt(document.getElementById("supplier").value, 10);

    if (Number.isNaN(departmentId) || Number.isNaN(supplierId)) {
        message.innerText = "Выберите отделение и поставщика";
        message.style.color = "crimson";
        return;
    }

    const obj = {
        name: document.getElementById("name").value.trim(),
        serialNumber: document.getElementById("serial").value.trim(),
        departmentId: departmentId,
        supplierId: supplierId,
        purchaseDate: new Date().toISOString(),
        nextMaintenanceDate: null
    };

    console.log("POST /api/equipment payload:", obj);

    const res = await fetch("/api/equipment", {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            "Authorization": "Bearer " + token
        },
        body: JSON.stringify(obj)
    });

    if (!res.ok) {
        const errorText = await res.text();
        console.error("POST /api/equipment failed:", res.status, errorText);
        message.innerText = "Ошибка создания: " + errorText;
        message.style.color = "crimson";
        return;
    }

    message.innerText = "Оборудование успешно создано";
    message.style.color = "green";

    document.getElementById("name").value = "";
    document.getElementById("serial").value = "";

    await load();
}

function getColor(status) {
    if (status === "Critical") return "red";
    if (status === "Warning") return "orange";
    return "green";
}

function toStatusRu(status) {
    if (status === "Critical") return "Критично";
    if (status === "Warning") return "Предупреждение";
    if (status === "Active") return "Активно";
    return status;
}

document.addEventListener("DOMContentLoaded", async () => {
    initCommonUi();
    if (getUserRole() !== "Admin") {
        const createBlock = document.getElementById("equipmentCreateBlock");
        if (createBlock) createBlock.style.display = "none";
    }
    await loadDropdowns();
    await load();
    await updateAdvancedStats();
});