<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import api from '@/Services/api.js'
import BilleteraWidget from '@/components/BilleteraWidget.vue'


const router = useRouter()
const historial = ref([])
const error = ref(null)
const transaccionSeleccionada = ref(null)
const mostrarModal = ref(false)
const modoEdicion = ref(false)
const transaccionEditada = ref({})
const datosExchanges = ref(null)

const urlsPorCripto = {
  'PAXG': 'https://criptoya.com/api/PAXG/ARS/0.1',
  'LINK': 'https://criptoya.com/api/LINK/ARS/0.1',
  'XRP':  'https://criptoya.com/api/XRP/ARS/0.1',
}

const obtenerHistorial = async () => {
  try {
    const respuesta = await api.get('/transacciones/historial')
    historial.value = respuesta.data
  } catch (err) {
    error.value = err.message || 'Error al cargar historial'
  }
}

const obtenerExchanges = async (cripto) => {
  const url = urlsPorCripto[cripto]
  if (!url) return
  const respuesta = await fetch(url)
  datosExchanges.value = await respuesta.json()
}

const actualizarCosto = () => {
  const exchange = transaccionEditada.value.exchange
  const cantidad = parseFloat(transaccionEditada.value.cantidad)
  if (!datosExchanges.value || !exchange || isNaN(cantidad)) return
  const precio = datosExchanges.value[exchange]?.ask
  if (precio) {
    transaccionEditada.value.costo = (cantidad * precio).toFixed(2)
  }
}

const verDetalles = async (transaccion) => {
  transaccionSeleccionada.value = transaccion
  transaccionEditada.value = { ...transaccion }
  modoEdicion.value = false
  mostrarModal.value = true
  await obtenerExchanges(transaccion.cripto)
}

const cerrarModal = () => {
  mostrarModal.value = false
  transaccionSeleccionada.value = null
  modoEdicion.value = false
}

const eliminar = async (id) => {
  if (!confirm('¿Seguro que querés eliminar esta transacción?')) return
  try {
    await api.delete(`/transacciones/eliminar/${id}`)
    historial.value = historial.value.filter(t => t.id !== id)
    cerrarModal()
  } catch (err) {
    alert('Error al eliminar: ' + err.message)
  }
}

const guardarEdicion = async () => {
  try {
    await api.put(`/transacciones/editar/${transaccionEditada.value.id}`, transaccionEditada.value)
    const index = historial.value.findIndex(t => t.id === transaccionEditada.value.id)
    historial.value[index] = { ...transaccionEditada.value }
    cerrarModal()
    alert('Transacción editada correctamente')
  } catch (err) {
    alert('Error al editar: ' + err.message)
  }
}

const formatearFecha = (fecha) => {
  if (!fecha) return '—'
  return new Date(fecha).toLocaleString('es-AR')
}

onMounted(() => {
  obtenerHistorial()
})

const volver = () => {
  router.push('/')
}
</script>

<template>
  <div class="container">
     <BilleteraWidget />
    <div class="zona-tabla">
      <div v-if="error" class="error">{{ error }}</div>
      <div v-else-if="historial.length === 0">Cargando historial...</div>
      <table v-else>
        <thead>
          <tr>
            <th>Cripto</th>
            <th>Exchange</th>
            <th>Acción</th>
            <th>Cantidad</th>
            <th>Costo</th>
            <th>Fecha</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="transaccion in historial" :key="transaccion.id">
            <td>{{ transaccion.cripto }}</td>
            <td>{{ transaccion.exchange }}</td>
            <td>{{ transaccion.accion }}</td>
            <td>{{ transaccion.cantidad }}</td>
            <td>{{ transaccion.costo }}</td>
            <td>{{ formatearFecha(transaccion.fecha) }}</td>
            <td>
              <button @click="verDetalles(transaccion)">Mostrar más</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <div class="zona-controles">
      <button @click="volver">Volver</button>
    </div>

    <div v-if="mostrarModal" class="modal-overlay" @click.self="cerrarModal">
      <div class="modal">

        <div v-if="!modoEdicion">
          <h2>Detalle de transacción</h2>
          <table class="tabla-detalle">
            <tr><th>ID</th><td>{{ transaccionSeleccionada.id }}</td></tr>
            <tr><th>Cripto</th><td>{{ transaccionSeleccionada.cripto }}</td></tr>
            <tr><th>Exchange</th><td>{{ transaccionSeleccionada.exchange }}</td></tr>
            <tr><th>Acción</th><td>{{ transaccionSeleccionada.accion }}</td></tr>
            <tr><th>Cantidad</th><td>{{ transaccionSeleccionada.cantidad }}</td></tr>
            <tr><th>Costo</th><td>{{ transaccionSeleccionada.costo }}</td></tr>
            <tr><th>Fecha</th><td>{{ formatearFecha(transaccionSeleccionada.fecha) }}</td></tr>
          </table>
          <div class="modal-botones">
            <button @click="modoEdicion = true">Editar</button>
            <button class="btn-eliminar" @click="eliminar(transaccionSeleccionada.id)">Eliminar</button>
            <button @click="cerrarModal">Cerrar</button>
          </div>
        </div>

        <div v-else>
          <h2>Editar transacción</h2>
          <table class="tabla-detalle">
            <tr>
              <th>Cripto</th>
              <td>{{ transaccionEditada.cripto }}</td>
            </tr>
            <tr>
              <th>Exchange</th>
              <td>
                <select v-model="transaccionEditada.exchange" @change="actualizarCosto">
                  <option v-for="exchange in Object.keys(datosExchanges || {})" :key="exchange" :value="exchange">
                    {{ exchange }}
                  </option>
                </select>
              </td>
            </tr>
            <tr>
              <th>Cantidad</th>
              <td><input type="number" v-model="transaccionEditada.cantidad" @input="actualizarCosto" /></td>
            </tr>
            <tr>
              <th>Costo</th>
              <td>{{ transaccionEditada.costo }}</td>
            </tr>
          </table>
          <div class="modal-botones">
            <button @click="guardarEdicion">Guardar</button>
            <button @click="modoEdicion = false">Cancelar</button>
          </div>
        </div>

      </div>
    </div>

  </div>
</template>

<style scoped>
.container {
  display: flex;
  flex-direction: column;
  height: 100vh;
  padding: 1rem;
  box-sizing: border-box;
  background: rgb(34, 20, 20);
}

.zona-tabla {
  flex: 1;
  overflow-y: auto;
  margin-bottom: 1rem;
  
}

.zona-controles {
  flex-shrink: 0;
  display: flex;
  gap: 0.5rem;
  align-items: center;
  padding-top: 0.75rem;
  border-top: 1px solid #e5e7eb;
}

table {
  width: 100%;
  border-collapse: collapse;
}

th, td {
  text-align: left;
  padding: 10px 14px;
  border-bottom: 1px solid #e5e7eb;
}

th {
  font-size: 13px;
  color: #6b7280;
  text-transform: uppercase;
}

.modal-overlay {
  position: fixed;
  top: 0; left: 0;
  width: 100%; height: 100%;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 100;
}

.modal {
  background: rgb(7, 6, 6);
  padding: 2rem;
  border-radius: 12px;
  min-width: 400px;
  max-width: 90%;
}

.modal h2 {
  margin-top: 0;
  margin-bottom: 1rem;
  font-size: 18px;
}

.tabla-detalle {
  width: 100%;
  margin-bottom: 1.5rem;
}

.tabla-detalle th {
  color: #6b7280;
  font-size: 13px;
  text-transform: uppercase;
  width: 35%;
}

.tabla-detalle td input,
.tabla-detalle td select {
  width: 100%;
  padding: 6px 8px;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  font-size: 14px;
  box-sizing: border-box;
}

.modal-botones {
  display: flex;
  gap: 0.5rem;
  justify-content: flex-end;
}

.btn-eliminar {
  background: #fee2e2;
  color: #991b1b;
  border: none;
}

.btn-eliminar:hover {
  background: #fecaca;
}
</style>