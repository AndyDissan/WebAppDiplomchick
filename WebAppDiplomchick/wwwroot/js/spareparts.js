function setMessage(text, isError = false) {
    const message = document.getElementById("message");
    message.innerText = text;
    message.style.color = isError ? "crimson" : "#0f7a45";
}

async function api(url, options = {}) {
    const token = getTokenOrRedirect();
    if (!token) return null;
    const headers = options.headers || {};
    headers.Authorization = "Bearer " + token;
    if (!headers["Content-Type"] && options.method && options.method !== "GET") {
        headers["Content-Type"] = "application/json";
    }

    const res = await fetch(url, { ...options, headers });
    if (!res.ok) {
        const text = await res.text();
        throw new Error(text || "Request failed");
    }
    if (res.status === 204) return null;
    return res.json();
}

async function loadEquipment() {
    const data = await api("/api/equipment");
    if (!data) return;
    const select = document.getElementById("equipment");
    select.innerHTML = "<option value=''>Общий склад (без привязки)</option>";
    data.forEach(x => {
        select.innerHTML += `<option value="${x.id}">${x.name}</option>`;
    });
}

function render(data) {
    const table = document.getElementById("table");
    table.innerHTML = "";
    const canManage = getUserRole() === "Admin";

    if (data.length === 0) {
        renderEmptyStateRow("table", 7, "Запчасти не найдены");
        return;
    }

    data.forEach(x => {
        const status = x.isLowStock ? "Низкий остаток" : "Норма";
        const badgeClass = x.isLowStock ? "badge-danger" : "badge-ok";
        table.innerHTML += `
            <tr>
                <td>${x.name}</td>
                <td>${x.partNumber}</td>
                <td>${x.equipmentName ?? "-"}</td>
                <td>${x.quantityInStock}</td>
                <td>${x.minimumRequired}</td>
                <td><span class="badge ${badgeClass}">${status}</span></td>
                <td>
                    ${canManage
                        ? `<button onclick="adjustStock(${x.id}, 'restock')">+1</button>
                           <button onclick="adjustStock(${x.id}, 'consume')">-1</button>`
                        : "-"}
                </td>
            </tr>
        `;
    });
}

async function loadParts() {
    try {
        const search = document.getElementById("search").value.trim();
        const params = new URLSearchParams();
        if (search) params.append("search", search);
        const data = await api("/api/spare-parts" + (params.toString() ? `?${params}` : ""));
        if (!data) return;
        render(data);
        setMessage(`Загружено позиций: ${data.length}`);
    } catch (err) {
        console.error(err);
        setMessage("Не удалось загрузить запчасти", true);
    }
}

async function loadLowStock() {
    try {
        const data = await api("/api/spare-parts/low-stock");
        if (!data) return;
        render(data);
        setMessage(`Позиций с низким остатком: ${data.length}`);
    } catch (err) {
        console.error(err);
        setMessage("Не удалось загрузить низкий остаток", true);
    }
}

async function createPart() {
    try {
        const equipmentRaw = document.getElementById("equipment").value;
        const quantity = parseInt(document.getElementById("quantity").value, 10);
        const minimum = parseInt(document.getElementById("minimum").value, 10);

        if (Number.isNaN(quantity) || Number.isNaN(minimum)) {
            setMessage("Укажите количество и минимальный остаток", true);
            return;
        }

        await api("/api/spare-parts", {
            method: "POST",
            body: JSON.stringify({
                name: document.getElementById("name").value.trim(),
                partNumber: document.getElementById("partNumber").value.trim(),
                quantityInStock: quantity,
                minimumRequired: minimum,
                equipmentId: equipmentRaw ? parseInt(equipmentRaw, 10) : null
            })
        });

        setMessage("Запчасть успешно создана");
        document.getElementById("name").value = "";
        document.getElementById("partNumber").value = "";
        document.getElementById("quantity").value = "";
        document.getElementById("minimum").value = "";
        document.getElementById("equipment").value = "";
        await loadParts();
    } catch (err) {
        console.error(err);
        setMessage("Не удалось создать запчасть", true);
    }
}

async function adjustStock(id, mode) {
    try {
        await api(`/api/spare-parts/${id}/${mode}`, {
            method: "PUT",
            body: JSON.stringify({ amount: 1 })
        });
        await loadParts();
    } catch (err) {
        console.error(err);
        setMessage("Ошибка операции со складом", true);
    }
}

document.addEventListener("DOMContentLoaded", async () => {
    initCommonUi();
    if (getUserRole() !== "Admin") {
        const createButton = document.querySelector("button[onclick='createPart()']");
        if (createButton) createButton.style.display = "none";
    }
    if (!getTokenOrRedirect()) return;
    await loadEquipment();
    await loadParts();
});
