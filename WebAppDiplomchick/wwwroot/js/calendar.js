let currentView = "month";
let cursorDate = new Date();

function startOfDay(date) {
    const d = new Date(date);
    d.setHours(0, 0, 0, 0);
    return d;
}

function formatYmd(date) {
    return date.toISOString().slice(0, 10);
}

async function fetchMaintenanceRange(start, end) {
    const token = getTokenOrRedirect();
    if (!token) return [];
    const params = new URLSearchParams({
        from: formatYmd(start),
        to: formatYmd(end)
    });
    const res = await fetch(`/api/maintenance?${params.toString()}`, {
        headers: { Authorization: "Bearer " + token }
    });
    if (!res.ok) throw new Error(await res.text());
    return await res.json();
}

function setView(view) {
    currentView = view;
    renderCalendar();
}

function prevPeriod() {
    if (currentView === "month") {
        cursorDate = new Date(cursorDate.getFullYear(), cursorDate.getMonth() - 1, 1);
    } else {
        cursorDate = new Date(cursorDate.getFullYear(), cursorDate.getMonth(), cursorDate.getDate() - 7);
    }
    renderCalendar();
}

function nextPeriod() {
    if (currentView === "month") {
        cursorDate = new Date(cursorDate.getFullYear(), cursorDate.getMonth() + 1, 1);
    } else {
        cursorDate = new Date(cursorDate.getFullYear(), cursorDate.getMonth(), cursorDate.getDate() + 7);
    }
    renderCalendar();
}

function getRange() {
    if (currentView === "month") {
        const start = new Date(cursorDate.getFullYear(), cursorDate.getMonth(), 1);
        const end = new Date(cursorDate.getFullYear(), cursorDate.getMonth() + 1, 0);
        return { start, end };
    }
    const day = startOfDay(cursorDate).getDay() || 7;
    const start = new Date(cursorDate);
    start.setDate(cursorDate.getDate() - day + 1);
    const end = new Date(start);
    end.setDate(start.getDate() + 6);
    return { start: startOfDay(start), end: startOfDay(end) };
}

function bucketByDay(data) {
    const map = new Map();
    data.forEach(item => {
        const key = formatYmd(new Date(item.scheduledDate));
        if (!map.has(key)) map.set(key, []);
        map.get(key).push(item);
    });
    return map;
}

function shortStatus(status) {
    if (status === "Overdue") return "Просрочено";
    if (status === "Completed") return "Завершено";
    return "Запланировано";
}

async function renderCalendar() {
    try {
        const grid = document.getElementById("calendarGrid");
        const title = document.getElementById("calendarTitle");
        const { start, end } = getRange();
        const data = await fetchMaintenanceRange(start, end);
        const byDay = bucketByDay(data);

        title.innerText = currentView === "month"
            ? cursorDate.toLocaleDateString(undefined, { month: "long", year: "numeric" })
            : `${start.toLocaleDateString()} - ${end.toLocaleDateString()} (неделя)`;

        grid.innerHTML = "";

        let days = [];
        if (currentView === "month") {
            const first = new Date(start);
            first.setDate(1 - ((first.getDay() || 7) - 1));
            for (let i = 0; i < 42; i++) {
                const d = new Date(first);
                d.setDate(first.getDate() + i);
                days.push(d);
            }
        } else {
            for (let i = 0; i < 7; i++) {
                const d = new Date(start);
                d.setDate(start.getDate() + i);
                days.push(d);
            }
        }

        days.forEach(day => {
            const key = formatYmd(day);
            const items = byDay.get(key) || [];
            const inCurrentMonth = day.getMonth() === cursorDate.getMonth();
            const cell = document.createElement("div");
            cell.className = `calendar-cell ${inCurrentMonth ? "" : "calendar-cell-muted"}`.trim();
            cell.innerHTML = `
                <div class="calendar-day">${day.getDate()}</div>
                ${items.slice(0, 3).map(x => `<div class="calendar-item">${x.equipmentName} · ${shortStatus(x.status)}</div>`).join("")}
                ${items.length > 3 ? `<div class="calendar-more">+${items.length - 3} еще</div>` : ""}
            `;
            grid.appendChild(cell);
        });
    } catch (err) {
        console.error(err);
        const grid = document.getElementById("calendarGrid");
        grid.innerHTML = "<div class='panel'>Не удалось загрузить календарь</div>";
    }
}

document.addEventListener("DOMContentLoaded", async () => {
    initCommonUi();
    await renderCalendar();
});