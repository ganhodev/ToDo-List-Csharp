const API_URL = "/api/tarefa";

const form = document.getElementById("form-tarefa");
const inputTitulo = document.getElementById("input-titulo");
const listaTarefas = document.getElementById("lista-tarefas");

async function carregarTarefas() {
    const response = await fetch(API_URL);
    const tarefas = await response.json();

    listaTarefas.innerHTML = "";

    tarefas.forEach(tarefa => {
        const li = document.createElement("li");
        if (tarefa.estadoTarefa) {
            li.classList.add("concluida");
        }

        li.innerHTML = `
            <span>${tarefa.tituloTarefa}</span>
            <div>
                <button class="completar" onclick="completarTarefa(${tarefa.idTarefa})">✔</button>
                <button onclick="removerTarefa(${tarefa.idTarefa})">🗑</button>
            </div>
        `;

        listaTarefas.appendChild(li);
    });
}

form.addEventListener("submit", async (event) => {
    event.preventDefault();

    const titulo = inputTitulo.value.trim();
    if (!titulo) return;

    await fetch(API_URL, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ tituloTarefa: titulo })
    });

    inputTitulo.value = "";
    carregarTarefas();
});

async function completarTarefa(id) {
    await fetch(`${API_URL}/${id}/completar`, {
        method: "PATCH"
    });

    carregarTarefas();
}

async function removerTarefa(id) {
    await fetch(`${API_URL}/${id}`, {
        method: "DELETE"
    });

    carregarTarefas();
}

carregarTarefas();