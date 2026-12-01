const API = "/api";

let asesoresCache = [];

document.addEventListener("DOMContentLoaded", () => {
    cargarAsesores();
    cargarClientes();

    document.getElementById("btnConsultar").addEventListener("click", consultarPorAsesor);
    document.getElementById("formCliente").addEventListener("submit", guardarCliente);
    document.getElementById("formAsesor").addEventListener("submit", guardarAsesor);
});

function mostrarAlerta(mensaje, tipo) {
    const placeholder = document.getElementById("alertPlaceholder");
    placeholder.innerHTML = `
        <div class="alert alert-${tipo} alert-dismissible fade show" role="alert">
            ${mensaje}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        </div>`;
}

async function obtenerJson(url, opciones) {
    const respuesta = await fetch(url, opciones);
    const cuerpo = await respuesta.json();
    return { ok: respuesta.ok, cuerpo };
}

// ---------------------------------------------------------------------------
// Asesores
// ---------------------------------------------------------------------------

async function cargarAsesores() {
    const { cuerpo } = await obtenerJson(`${API}/asesores`);
    asesoresCache = cuerpo.data ?? [];

    pintarTablaAsesores();
    llenarSelectAsesores("selectAsesorConsulta", true);
    llenarSelectAsesores("clienteAsesorId", false);
    llenarSelectJefesInmediatos();
}

function pintarTablaAsesores() {
    const tbody = document.getElementById("tablaAsesores");
    tbody.innerHTML = asesoresCache.map(a => `
        <tr>
            <td>${a.codigoUnico}</td>
            <td>${a.nombre}</td>
            <td>${esJefeDeGrupo(a) ? "Nivel 1 — Jefe de Grupo" : "Nivel 2 — Asesor normal"}</td>
            <td>${a.jefeInmediatoNombre ?? "—"}</td>
            <td class="text-end">
                <button class="btn btn-sm btn-outline-primary" onclick="editarAsesor(${a.id})">Editar</button>
                <button class="btn btn-sm btn-outline-danger" onclick="eliminarAsesor(${a.id})">Eliminar</button>
            </td>
        </tr>`).join("");
}

function esJefeDeGrupo(asesor) {
    return asesor.nivel === 1 || asesor.nivel === "JefeDeGrupo";
}

function llenarSelectAsesores(selectId, incluirVacio) {
    const select = document.getElementById(selectId);
    const opciones = asesoresCache.map(a =>
        `<option value="${a.id}">${a.codigoUnico} — ${a.nombre} (${esJefeDeGrupo(a) ? "Jefe de Grupo" : "Asesor"})</option>`).join("");
    select.innerHTML = (incluirVacio ? "" : `<option value="">(sin asignar)</option>`) + opciones;
}

function llenarSelectJefesInmediatos() {
    const select = document.getElementById("asesorJefeInmediatoId");
    const jefes = asesoresCache.filter(esJefeDeGrupo);
    select.innerHTML = `<option value="">(sin asignar)</option>` +
        jefes.map(j => `<option value="${j.id}">${j.codigoUnico} — ${j.nombre}</option>`).join("");
}

function toggleJefeInmediato() {
    const nivel = document.getElementById("asesorNivel").value;
    document.getElementById("grupoJefeInmediato").style.display = nivel === "1" ? "none" : "block";
}

function abrirNuevoAsesor() {
    document.getElementById("formAsesor").reset();
    document.getElementById("asesorId").value = "";
    document.getElementById("tituloModalAsesor").textContent = "Nuevo asesor";
    toggleJefeInmediato();
}

function editarAsesor(id) {
    const a = asesoresCache.find(x => x.id === id);
    if (!a) return;

    document.getElementById("asesorId").value = a.id;
    document.getElementById("asesorCodigo").value = a.codigoUnico;
    document.getElementById("asesorNombre").value = a.nombre;
    document.getElementById("asesorNivel").value = esJefeDeGrupo(a) ? "1" : "2";
    document.getElementById("asesorJefeInmediatoId").value = a.jefeInmediatoId ?? "";
    document.getElementById("tituloModalAsesor").textContent = "Editar asesor";
    toggleJefeInmediato();

    new bootstrap.Modal(document.getElementById("modalAsesor")).show();
}

async function guardarAsesor(evento) {
    evento.preventDefault();

    const id = document.getElementById("asesorId").value;
    const dto = {
        codigoUnico: document.getElementById("asesorCodigo").value.trim(),
        nombre: document.getElementById("asesorNombre").value.trim(),
        nivel: parseInt(document.getElementById("asesorNivel").value, 10),
        jefeInmediatoId: document.getElementById("asesorJefeInmediatoId").value
            ? parseInt(document.getElementById("asesorJefeInmediatoId").value, 10)
            : null
    };

    const url = id ? `${API}/asesores/${id}` : `${API}/asesores`;
    const metodo = id ? "PUT" : "POST";

    const { ok, cuerpo } = await obtenerJson(url, {
        method: metodo,
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(dto)
    });

    mostrarAlerta(cuerpo.mensaje, ok ? "success" : "danger");
    if (ok) {
        bootstrap.Modal.getInstance(document.getElementById("modalAsesor")).hide();
        await cargarAsesores();
        await cargarClientes();
    }
}

async function eliminarAsesor(id) {
    if (!confirm("¿Eliminar este asesor?")) return;

    const { ok, cuerpo } = await obtenerJson(`${API}/asesores/${id}`, { method: "DELETE" });
    mostrarAlerta(cuerpo.mensaje, ok ? "success" : "danger");
    if (ok) await cargarAsesores();
}

// ---------------------------------------------------------------------------
// Clientes
// ---------------------------------------------------------------------------

let clientesCache = [];

async function cargarClientes() {
    const { cuerpo } = await obtenerJson(`${API}/clientes`);
    clientesCache = cuerpo.data ?? [];
    pintarTablaClientes(clientesCache, "tablaClientes", true);
}

function pintarTablaClientes(lista, tbodyId, conAcciones) {
    const tbody = document.getElementById(tbodyId);
    tbody.innerHTML = lista.map(c => `
        <tr>
            <td>${c.codigoUnico}</td>
            <td>${c.nombre}</td>
            <td>${c.direccion}</td>
            <td>${c.telefono}</td>
            <td>${c.email}</td>
            <td>${c.asesorNombre ?? "—"}</td>
            ${conAcciones ? `
            <td class="text-end">
                <button class="btn btn-sm btn-outline-primary" onclick="editarCliente(${c.id})">Editar</button>
                <button class="btn btn-sm btn-outline-danger" onclick="eliminarCliente(${c.id})">Eliminar</button>
            </td>` : ""}
        </tr>`).join("") || `<tr><td colspan="7" class="text-center text-muted">Sin resultados</td></tr>`;
}

function abrirNuevoCliente() {
    document.getElementById("formCliente").reset();
    document.getElementById("clienteId").value = "";
    document.getElementById("tituloModalCliente").textContent = "Nuevo cliente";
}

function editarCliente(id) {
    const c = clientesCache.find(x => x.id === id);
    if (!c) return;

    document.getElementById("clienteId").value = c.id;
    document.getElementById("clienteCodigo").value = c.codigoUnico;
    document.getElementById("clienteNombre").value = c.nombre;
    document.getElementById("clienteDireccion").value = c.direccion;
    document.getElementById("clienteTelefono").value = c.telefono;
    document.getElementById("clienteEmail").value = c.email;
    document.getElementById("clienteAsesorId").value = c.asesorId ?? "";
    document.getElementById("tituloModalCliente").textContent = "Editar cliente";

    new bootstrap.Modal(document.getElementById("modalCliente")).show();
}

async function guardarCliente(evento) {
    evento.preventDefault();

    const id = document.getElementById("clienteId").value;
    const dto = {
        codigoUnico: document.getElementById("clienteCodigo").value.trim(),
        nombre: document.getElementById("clienteNombre").value.trim(),
        direccion: document.getElementById("clienteDireccion").value.trim(),
        telefono: document.getElementById("clienteTelefono").value.trim(),
        email: document.getElementById("clienteEmail").value.trim(),
        asesorId: document.getElementById("clienteAsesorId").value
            ? parseInt(document.getElementById("clienteAsesorId").value, 10)
            : null
    };

    const url = id ? `${API}/clientes/${id}` : `${API}/clientes`;
    const metodo = id ? "PUT" : "POST";

    const { ok, cuerpo } = await obtenerJson(url, {
        method: metodo,
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(dto)
    });

    mostrarAlerta(cuerpo.mensaje, ok ? "success" : "danger");
    if (ok) {
        bootstrap.Modal.getInstance(document.getElementById("modalCliente")).hide();
        await cargarClientes();
    }
}

async function eliminarCliente(id) {
    if (!confirm("¿Eliminar este cliente?")) return;

    const { ok, cuerpo } = await obtenerJson(`${API}/clientes/${id}`, { method: "DELETE" });
    mostrarAlerta(cuerpo.mensaje, ok ? "success" : "danger");
    if (ok) await cargarClientes();
}

// ---------------------------------------------------------------------------
// Consulta jerárquica
// ---------------------------------------------------------------------------

async function consultarPorAsesor() {
    const asesorId = document.getElementById("selectAsesorConsulta").value;
    if (!asesorId) {
        mostrarAlerta("Seleccione un asesor para consultar.", "warning");
        return;
    }

    const { ok, cuerpo } = await obtenerJson(`${API}/clientes/por-asesor/${asesorId}`);
    if (!ok) {
        mostrarAlerta(cuerpo.mensaje, "danger");
        return;
    }

    pintarTablaClientes(cuerpo.data ?? [], "tablaConsulta", false);
}
